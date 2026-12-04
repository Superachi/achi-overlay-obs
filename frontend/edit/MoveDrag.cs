using Godot;

public class MoveDrag : WidgetDrag
{
	private readonly Vector2 _start;
	// From the mouse to the top-left corner of the widget.
	private readonly Vector2 _grabOffset;
	private readonly Vector2 _screen;

	public MoveDrag(OverlayWidget widget, Vector2 mouse, Vector2 screen) : base(widget)
	{
		_start = widget.Position;
		_grabOffset = widget.Position - mouse;
		_screen = screen;
	}

	public override void Update(Vector2 mouse)
	{
		Vector2 lowest = Vector2.One * MinVisible - Widget.Bounds.Size;
		Vector2 highest = _screen - Vector2.One * MinVisible;

		// Whole pixels, so images stay sharp.
		Widget.Position = (mouse + _grabOffset).Clamp(lowest, highest).Round();
	}

	public override void Finish(EditHistory history)
	{
		history.Move(Widget, _start, Widget.Position);
	}
}
