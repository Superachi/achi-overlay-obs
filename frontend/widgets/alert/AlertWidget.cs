using Godot;

// An image and a text that show for a while when something happens. Triggers call
// Show; nothing is on screen in between.
// Spec: https://github.com/Superachi/achi-overlay-obs/issues/18
public partial class AlertWidget : BoxWidget
{
	private static readonly Logger _log = Log.For("Alert");

	private const int DefaultTextSize = 48;

	private readonly AlertView _view;
	// The alert not yet shown, or null.
	private AlertContent _next;
	// Seconds the shown alert has left.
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
		if (_next is not null)
		{
			Begin(_next);
			_next = null;
		}
		else if (_view.Visible)
		{
			_left -= delta;
			if (_left <= 0)
				_view.Visible = false;
		}
	}

	private void Begin(AlertContent content)
	{
		_view.Text = content.Text;
		_view.Visible = true;
		_left = Settings.Duration;
		_log.Debug("Showing an alert on {Widget}", Name);
	}

	// A deleted widget keeps nothing to come back to.
	private void Stop()
	{
		_next = null;
		_view.Visible = false;
	}

	// Shows an alert. The one way in for every trigger.
	public void Show(AlertContent content)
	{
		_next = content;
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
