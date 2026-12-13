using Godot;

// An image and a text that show for a while when something happens. Triggers call
// Show; nothing is on screen in between.
// Spec: https://github.com/Superachi/achi-overlay-obs/issues/18
public partial class AlertWidget : BoxWidget
{
	private static readonly Logger _log = Log.For("Alert");

	private const int DefaultTextSize = 48;

	// Where the shown alert is.
	private enum Phase { None, Entering, Staying, Leaving }

	// The most alerts waiting, not counting the one shown.
	private const int MaxQueue = 20;

	// Alerts waiting their turn. Not saved.
	private readonly DialogueQueue<AlertContent> _queue = new();
	private readonly AlertView _view;
	private Phase _phase;
	// Seconds the shown alert has left to stay.
	private double _left;

	public const string TypeId = "alert_box";
	protected override string Type => TypeId;

	// Mirrored text would be unreadable.
	public override bool CanFlipHorizontally => false;
	public override bool CanFlipVertically => false;

	public AlertSettings Settings { get; } = new();

	public TextStyle Style { get; } = new(DefaultTextSize);

	public AlertWidget() : base(600, 400)
	{
		_view = new AlertView(Settings, Style) { Visible = false };
		ZIndex = 10;
	}

	public override void _Ready()
	{
		Content.AddChild(_view);
		_view.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
	}

	public override void _Process(double delta)
	{
		if (Deleted)
			Stop();

		_view.ShownScale = Scale.X;
		// While hidden, alerts wait.
		if (IsDrawn)
			Advance(delta);
	}

	private void Advance(double delta)
	{
		if (_phase == Phase.None)
		{
			if (_queue.TryTake(out AlertContent next))
				Begin(next);
		}
		else if (_phase == Phase.Entering && !_view.IsMoving)
		{
			_phase = Phase.Staying;
		}
		else if (_phase == Phase.Staying)
		{
			_left -= delta;
			if (_left > 0)
				return;

			_phase = Phase.Leaving;
			_view.Leave();
		}
		else if (_phase == Phase.Leaving && !_view.IsMoving)
		{
			End();
		}
	}

	private void Begin(AlertContent content)
	{
		_view.Enter(content.Text);
		Sounds.Play(Settings.Sound);
		_phase = Phase.Entering;
		_left = Settings.Duration;
		_log.Debug("Showing an alert on {Widget}", Name);
	}

	private void End()
	{
		_view.Clear();
		_phase = Phase.None;
	}

	// A deleted widget keeps nothing to come back to.
	private void Stop()
	{
		_queue.Trim(0);
		if (_phase != Phase.None)
			End();
	}

	// Shows an alert. The one way in for every trigger.
	public void Show(AlertContent content)
	{
		int dropped = _queue.Add(content, MaxQueue).Count;
		_log.Debug("Queued an alert on {Widget}, {Waiting} waiting", Name, _queue.Count);
		if (dropped > 0)
			_log.Info("Alert queue of {Widget} is full: dropped the oldest alert", Name);
	}

	public override ConfigTab[] ConfigTabs(WidgetActions actions) => AlertTabs.Create(this, actions);

	public override void Load(ConfigFile file)
	{
		base.Load(file);

		Settings.Load(file, Name);
		Style.Load(file, Name, "text");
	}

	public override void Save(ConfigFile file)
	{
		base.Save(file);

		Settings.Save(file, Name);
		Style.Save(file, Name, "text");
	}
}
