using Godot;

// Shows how loud the chosen microphone is: a graph of the last seconds, and a bar with a
// peak marker and the dB value. The graph is either precise (the level as it comes in) or
// smooth (the average of each 100 ms, drawn as a curve), the data a later widget can use.
// Not a real widget: the PNGTuber widget reads the same Microphone node. Asking for the
// level keeps the microphone open, so a hidden or deleted widget lets it close.
public partial class MicrophoneTestWidget : BoxWidget
{
	// Seconds between graph points.
	private const double PreciseInterval = 0.02;
	private const double SmoothInterval = 0.1;

	private readonly LevelMeter _meter = new() { CustomMinimumSize = new Vector2(0, 50) };
	private readonly LevelGraph _graph = new() { SizeFlagsVertical = SizeFlags.ExpandFill };
	private double _sinceGraph;
	// The levels seen since the last graph point, to average.
	private float _sum;
	private int _count;
	private bool _smooth = true;

	public const string TypeId = "test_microphone";
	protected override string Type => TypeId;

	public MicrophoneTestWidget() : base(300, 160) { }

	// Mirrored text would be unreadable.
	public override bool CanFlipHorizontally => false;
	public override bool CanFlipVertically => false;

	// Whether the graph is smooth rather than precise.
	public bool Smooth
	{
		get => _smooth;
		set
		{
			_smooth = value;
			_graph.Smooth = value;
			_graph.Configure(value ? SmoothInterval : PreciseInterval);
			_sinceGraph = 0;
			_sum = 0;
			_count = 0;
		}
	}

	public override void _Ready()
	{
		var rows = new VBoxContainer();
		rows.AddThemeConstantOverride("separation", 6);
		rows.AddChild(_graph);
		rows.AddChild(_meter);
		Content.AddChild(rows);
		rows.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
		Smooth = _smooth;
	}

	public override void _Process(double delta)
	{
		Microphone microphone = Microphone.Instance;
		if (!IsDrawn || microphone is null)
			return;

		microphone.Need();
		_meter.Show(microphone.LevelDb, microphone.PeakDb, MessageFor(microphone.Status));
		FeedGraph(microphone, delta);
	}

	public override WidgetProperty[] Properties(WidgetActions actions)
	{
		return [
			.. base.Properties(actions),
			new ToggleProperty("Smooth graph", () => Smooth,
				on => actions.SetSetting(this, this, PropertyName.Smooth, on), Reset: true)
			{
				Tooltip = "Off: the level as it comes in. On: the average of every 100 ms, as a curve.",
			},
		];
	}

	public override void Load(ConfigFile file)
	{
		base.Load(file);
		Smooth = file.GetValue(Name, "smooth", Smooth).AsBool();
	}

	public override void Save(ConfigFile file)
	{
		base.Save(file);
		file.SetValue(Name, "smooth", Smooth);
	}

	// Precise adds the latest raw level, smooth the average level of the period.
	private void FeedGraph(Microphone microphone, double delta)
	{
		bool listening = microphone.Status == MicrophoneStatus.Listening;
		_sum += listening ? microphone.LevelDb : AudioLevel.Floor;
		_count++;
		_sinceGraph += delta;
		if (_sinceGraph < _graph.Interval)
			return;

		float value = _smooth ? _sum / _count : listening ? microphone.RawDb : AudioLevel.Floor;
		// Keeps the remainder, so the points stay an exact interval apart whatever the frame
		// rate. A long frame adds the same value for each point it covers.
		while (_sinceGraph >= _graph.Interval)
		{
			_graph.Add(value);
			_sinceGraph -= _graph.Interval;
		}

		_sum = 0;
		_count = 0;
	}

	private static string MessageFor(MicrophoneStatus status)
	{
		return status switch
		{
			MicrophoneStatus.NotFound => "Microphone not found",
			MicrophoneStatus.CantOpen => "Can't open microphone",
			MicrophoneStatus.NoSignal => "No signal",
			_ => "",
		};
	}
}
