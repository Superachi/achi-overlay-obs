using Godot;

// Our own tooltip: fades and grows in next to the cursor after a short rest.
// It is a child of what it explains, on its own layer above all other UI.
public partial class Tooltip : CanvasLayer
{
	private const double Delay = 0.5;
	private const float CursorOffset = 10;
	private const int AboveEverything = 100;
	// Longer text wraps at this width.
	private const float MaxWidth = 300;

	// Looks defined in theme.tres. It must not catch the mouse.
	private readonly PanelContainer _panel = new()
	{
		ThemeTypeVariation = "HoverTooltip",
		MouseFilter = Control.MouseFilterEnum.Ignore,
	};
	private readonly Label _label = new();
	private readonly Transition _transition;
	private Control _target;
	private bool _hovered;
	private double _waited;

	// Godot needs a constructor without parameters.
	public Tooltip() { }

	private Tooltip(string text)
	{
		Layer = AboveEverything;
		_label.Text = text;
		_panel.AddChild(_label);
		AddChild(_panel);
		_transition = Transition.Attach(_panel, TransitionStyle.Pop);
	}

	public override void _Ready()
	{
		_target = GetParent<Control>();
		_target.MouseEntered += () => _hovered = true;
		_target.MouseExited += Dismiss;
		// A click hides it too.
		_target.GuiInput += @event =>
		{
			if (@event is InputEventMouseButton { Pressed: true })
				Dismiss();
		};
		// A layer stays visible when its parent is hidden, so check. Gone at once, as we
		// may be paused along with what we explain, such as a config menu's hidden tab.
		_target.VisibilityChanged += () =>
		{
			if (_target.IsVisibleInTree())
				return;

			Dismiss();
			_transition.Snap(false);
		};
	}

	public override void _Process(double delta)
	{
		if (_hovered && !_transition.IsShowing)
		{
			_waited += delta;

			if (_waited >= Delay)
				Appear();
		}
	}

	// Gives a control a tooltip. No text means no tooltip.
	public static void Attach(Control target, string text)
	{
		if (!string.IsNullOrEmpty(text))
			target.AddChild(new Tooltip(text));
	}

	// Below and right of the cursor, or the other side where the screen ends.
	private void Appear()
	{
		Wrap();
		_panel.ResetSize();
		Vector2 size = _panel.GetCombinedMinimumSize();
		Vector2 mouse = _target.GetViewport().GetMousePosition();
		Vector2 screen = _target.GetViewportRect().Size;

		bool fitsRight = mouse.X + CursorOffset + size.X <= screen.X;
		bool fitsBelow = mouse.Y + CursorOffset + size.Y <= screen.Y;

		_panel.Position = new Vector2(
			fitsRight ? mouse.X + CursorOffset : mouse.X - CursorOffset - size.X,
			fitsBelow ? mouse.Y + CursorOffset : mouse.Y - CursorOffset - size.Y);
		// Grow out of the corner nearest the cursor.
		_panel.PivotOffset = new Vector2(fitsRight ? 0 : size.X, fitsBelow ? 0 : size.Y);
		_transition.Show();
	}

	// Short text is as wide as it is; long text wraps at MaxWidth.
	private void Wrap()
	{
		_label.AutowrapMode = TextServer.AutowrapMode.Off;
		_label.CustomMinimumSize = Vector2.Zero;
		_label.ResetSize();

		if (_label.GetCombinedMinimumSize().X <= MaxWidth)
			return;

		// A wrapping label only knows its height once it has been laid out, which is
		// too late to size the panel: measure the wrapped text ourselves.
		Vector2 wrapped = _label.GetThemeFont("font").GetMultilineStringSize(_label.Text,
			HorizontalAlignment.Left, MaxWidth, _label.GetThemeFontSize("font_size"));
		_label.AutowrapMode = TextServer.AutowrapMode.WordSmart;
		_label.CustomMinimumSize = new Vector2(MaxWidth, Mathf.Ceil(wrapped.Y));
		_label.ResetSize();
	}

	private void Dismiss()
	{
		_hovered = false;
		_waited = 0;
		_transition.Hide();
	}
}
