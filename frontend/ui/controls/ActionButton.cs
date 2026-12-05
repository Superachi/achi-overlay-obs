using Godot;

// A button with an action plugged into it, which shrinks while clicked and can
// appear and disappear with SetShown.
// This outer control keeps its place in the layout, because containers reset
// the scale of their children. Only what is inside it scales: a frame for
// appearing, and the button in that for clicks.
public partial class ActionButton : Control
{
	private const float PressedScale = 0.9f;
	private const float ShrinkSpeed = 30;

	private readonly Button _button;
	private readonly SmoothValue _scale = new(ShrinkSpeed, 1);
	private bool _held;
	private readonly Control _frame = new() { MouseFilter = MouseFilterEnum.Ignore };
	private readonly Transition _appearance;

	// For a button whose text changes after it is made.
	public string Text
	{
		set => _button.Text = value;
	}

	// For a button whose icon changes after it is made.
	public Texture2D Icon
	{
		set => _button.Icon = value;
	}

	// Greyed out, and neither shrinks nor acts on a click.
	public bool Disabled
	{
		set => _button.Disabled = value;
	}

	// For subclasses that change how the button behaves.
	protected Button Button => _button;

	// Godot needs a constructor without parameters.
	public ActionButton() => _button = new Button();

	// Give a button of another kind, such as a CheckBox, to animate that instead.
	public ActionButton(MenuEntry entry, Button button = null)
	{
		_button = button ?? new Button();
		// Grows from the middle. Subscribed here, before the frame first gets a size.
		_frame.Resized += () => _frame.PivotOffset = _frame.Size / 2;
		_appearance = Transition.Attach(_frame, TransitionStyle.Pop);
		_appearance.Snap(true);
		// Only then do we give up our place in the layout.
		_appearance.Hidden += () => Visible = false;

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
		AddChild(_frame);
		_frame.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
		_frame.AddChild(_button);
		_button.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
		UpdateMinimumSize();
	}

	public override void _Notification(int what)
	{
		// A drag and drop takes the release, so we would stay shrunk.
		if (what == NotificationDragEnd)
			_held = false;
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

	// Fades and grows in, or shrinks out. Set Visible instead to do it at once.
	public void SetShown(bool shown)
	{
		if (shown)
		{
			// Starting from gone, unless we are turning around midway.
			if (!Visible)
				_appearance.Snap(false);

			Visible = true;
			_appearance.Show();
		}
		else if (Visible)
		{
			_appearance.Hide();
		}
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
