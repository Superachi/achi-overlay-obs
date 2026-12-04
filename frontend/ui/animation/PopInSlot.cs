using Godot;

// Holds a control that can pop in after a delay. We keep its place in the layout,
// because containers reset the scale of their children; only what is inside scales.
public partial class PopInSlot : Control
{
	private readonly Control _content;
	private Transition _appearance;
	// Seconds until the content starts to appear, or null if it isn't waiting.
	private double? _wait;

	// Godot needs a constructor without parameters.
	public PopInSlot() { }

	public PopInSlot(Control content)
	{
		_content = content;
		_appearance = Transition.Attach(content, TransitionStyle.Pop);
		_appearance.Snap(true);

		AddChild(content);
		content.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
		// A plain Control does not take the size of its children by itself.
		content.MinimumSizeChanged += UpdateMinimumSize;
		// Grows from the middle.
		content.Resized += () => content.PivotOffset = content.Size / 2;
	}

	public override Vector2 _GetMinimumSize()
	{
		return _content.GetCombinedMinimumSize();
	}

	public override void _Process(double delta)
	{
		if (_wait is not double wait)
			return;

		_wait = wait - delta;
		if (_wait > 0)
			return;

		_wait = null;
		_appearance.Show();
	}

	// Unseen, until PopIn or ShowAtOnce.
	public void Conceal()
	{
		_wait = null;
		_appearance.Snap(false);
		// Still laid out, only see-through: hidden text would not know its height.
		_content.Visible = true;
	}

	public void PopIn(double delay)
	{
		Conceal();
		_wait = delay;
	}

	public void ShowAtOnce()
	{
		_wait = null;
		_appearance.Snap(true);
	}
}
