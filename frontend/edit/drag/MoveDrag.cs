using Godot;

public class MoveDrag : WidgetDrag
{
	private readonly Vector2 _start;
	// From the mouse to the top-left corner of the widget.
	private readonly Vector2 _grabOffset;

	// Whether the widget has left its place, even if it came back.
	private bool _moved;

	public MoveDrag(OverlayWidget widget, Vector2 mouse) : base(widget)
	{
		_start = widget.Position;
		_grabOffset = widget.Position - mouse;
	}

	public override void Update(Vector2 mouse)
	{
		// Whole pixels, so images stay sharp.
		Widget.Position = Widget.KeepOnScreen(mouse + _grabOffset).Round();
		_moved |= Widget.Position != _start;
	}

	public override void Finish(EditHistory history)
	{
		history.Move(Widget, _start, Widget.Position);
	}

	// A press and release without a drag is a click on the widget.
	public void ClickIfNotMoved()
	{
		if (!_moved)
			Widget.Click();
	}
}
