using Godot;

public class MoveDrag : WidgetDrag
{
	// Cell size in pixels for Ctrl. One constant, so a setting can replace it.
	public const float GridSize = 32;

	private readonly Vector2 _start;
	// From the mouse to the top-left corner of the widget.
	private readonly Vector2 _grabOffset;
	// Which line Shift last kept the widget on, for when both are as far.
	private bool _horizontal = true;

	public MoveDrag(OverlayWidget widget, Vector2 mouse) : base(widget)
	{
		_start = widget.Position;
		_grabOffset = widget.Position - mouse;
	}

	public override void Update(Vector2 mouse)
	{
		Vector2 wanted = mouse + _grabOffset;
		bool locked = Input.IsKeyPressed(Key.Shift);
		if (locked)
			wanted = DragConstraints.LockToAxis(_start, wanted, _horizontal, out _horizontal);

		// With a line lock, only the axis that moves is on the grid.
		if (Input.IsKeyPressed(Key.Ctrl))
			wanted = DragConstraints.SnapToGrid(wanted, GridSize, !locked || _horizontal, !locked || !_horizontal);

		// The screen's limit wins over the grid. Whole pixels, so images stay sharp.
		Widget.Position = Widget.KeepOnScreen(wanted).Round();
	}

	public override void Finish(EditHistory history)
	{
		history.Move(Widget, _start, Widget.Position);
	}
}
