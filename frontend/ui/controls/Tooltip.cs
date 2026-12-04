using Godot;

// Our own tooltip: fades and grows in next to the cursor after a short rest.
// It is a child of what it explains, on its own layer above all other UI.
public partial class Tooltip : CanvasLayer
{
	private const double Delay = 0.5;
	private const float CursorOffset = 10;
	private const float StartScale = 0.8f;
	private const float AnimationSpeed = 20;
	private const int AboveEverything = 100;

	// Looks defined in theme.tres. It must not catch the mouse.
	private readonly PanelContainer _panel = new()
	{
		ThemeTypeVariation = "HoverTooltip",
		MouseFilter = Control.MouseFilterEnum.Ignore,
		Visible = false,
	};
	private readonly SmoothValue _shown = new(AnimationSpeed);
	private Control _target;
	private bool _hovered;
	private double _waited;

	// Godot needs a constructor without parameters.
	public Tooltip() { }

	private Tooltip(string text)
	{
		Layer = AboveEverything;
		_panel.AddChild(new Label { Text = text });
		AddChild(_panel);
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
	}

	public override void _Process(double delta)
	{
		// A layer stays visible when its parent is hidden, so check.
		if (!_target.IsVisibleInTree())
			Dismiss();

		if (_hovered && _shown.Target == 0)
		{
			_waited += delta;

			if (_waited >= Delay)
				Appear();
		}

		float shown = _shown.Update(delta);

		_panel.Visible = shown > 0;
		_panel.Modulate = new Color(1, 1, 1, shown);
		_panel.Scale = Vector2.One * Mathf.Lerp(StartScale, 1, shown);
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
		_shown.Target = 1;
	}

	private void Dismiss()
	{
		_hovered = false;
		_waited = 0;
		_shown.Target = 0;
	}
}
