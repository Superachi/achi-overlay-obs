using Godot;

// Shows how loud the chosen microphone is: a graph of the last seconds, and a bar with a
// peak marker and the dB value.
// Not a real widget: the PNGTuber widget reads the same Microphone node. Asking for the
// level keeps the microphone open, so a hidden or deleted widget lets it close.
public partial class MicrophoneTestWidget : BoxWidget
{
	private readonly LevelMeter _meter = new() { CustomMinimumSize = new Vector2(0, 50) };
	private readonly LevelGraph _graph = new() { SizeFlagsVertical = SizeFlags.ExpandFill };
	private double _sinceGraph;

	public const string TypeId = "test_microphone";
	protected override string Type => TypeId;

	public MicrophoneTestWidget() : base(300, 160) { }

	// Mirrored text would be unreadable.
	public override bool CanFlipHorizontally => false;
	public override bool CanFlipVertically => false;

	public override void _Ready()
	{
		var rows = new VBoxContainer();
		rows.AddThemeConstantOverride("separation", 6);
		rows.AddChild(_graph);
		rows.AddChild(_meter);
		Content.AddChild(rows);
		rows.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
	}

	public override void _Process(double delta)
	{
		Microphone microphone = Microphone.Instance;
		if (!IsDrawn || microphone is null)
			return;

		microphone.Need();
		_meter.Show(microphone.LevelDb, microphone.PeakDb, MessageFor(microphone.Status));

		_sinceGraph += delta;
		if (_sinceGraph >= LevelGraph.Interval)
		{
			_sinceGraph = 0;
			bool listening = microphone.Status == MicrophoneStatus.Listening;
			_graph.Add(listening ? microphone.LevelDb : AudioLevel.Floor);
		}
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
