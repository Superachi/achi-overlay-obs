using Godot;

// A button with an action plugged into it, which shrinks while clicked.
// This outer control keeps its place in the layout, because containers reset
// the scale of their children. Only the button inside it scales.
public partial class ActionButton : Control
{
	private const float PressedScale = 0.9f;
	private const float ShrinkSpeed = 30;

	private readonly Button _button = new();
	private readonly SmoothValue _scale = new(ShrinkSpeed, 1);
	private bool _held;

	// For subclasses that change how the button behaves.
	protected Button Button => _button;

	// Godot needs a constructor without parameters.
	public ActionButton() { }

	public ActionButton(MenuEntry entry)
	{
		_button.Text = entry.Label;
		Tooltip.Attach(_button, entry.Tooltip);
		_button.Icon = entry.Icon;

		if (entry.Style is not null)
			_button.ThemeTypeVariation = entry.Style;

		_button.ButtonDown += OnButtonDown;
		_button.ButtonUp += OnButtonUp;
		_button.Pressed += OnPressed;

		if (entry.OnPressed is not null)
			_button.Pressed += entry.OnPressed;
	}

	public override void _Ready()
	{
		_button.MinimumSizeChanged += UpdateMinimumSize;
		AddChild(_button);
		_button.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
		UpdateMinimumSize();
	}

	// A plain Control does not take the size of its children by itself.
	public override Vector2 _GetMinimumSize()
	{
		return _button.GetCombinedMinimumSize();
	}

	public override void _Process(double delta)
	{
		float scale = _scale.Update(delta);

		// After a quick click, finish shrinking before growing back.
		if (!_held && scale <= PressedScale + 0.01f)
			_scale.Target = 1;

		// Scale around the middle.
		_button.PivotOffset = _button.Size / 2;
		_button.Scale = Vector2.One * scale;
	}

	// For subclasses that do something of their own on a click.
	protected virtual void OnPressed() { }

	private void OnButtonDown()
	{
		_held = true;
		_scale.Target = PressedScale;
	}

	private void OnButtonUp()
	{
		_held = false;
	}
}
