using Godot;

// Small steps that change where a drag wants to put a widget. Static, so moving,
// scaling or resizing can all use them.
public static class DragConstraints
{
	// Keeps the movement along one axis: whichever has moved further from the start.
	// On a tie, the axis used last (lastHorizontal), so it doesn't flip back and forth.
	public static Vector2 LockToAxis(Vector2 start, Vector2 wanted, bool lastHorizontal,
		out bool horizontal)
	{
		Vector2 moved = (wanted - start).Abs();
		horizontal = moved.X == moved.Y ? lastHorizontal : moved.X > moved.Y;
		return horizontal ? new Vector2(wanted.X, start.Y) : new Vector2(start.X, wanted.Y);
	}

	// The nearest point on a grid of square cells, from the screen's top-left corner.
	// Only along the axes asked for: a locked axis keeps its value.
	public static Vector2 SnapToGrid(Vector2 wanted, float cell, bool snapX = true, bool snapY = true)
	{
		Vector2 snapped = (wanted / cell).Round() * cell;
		return new Vector2(snapX ? snapped.X : wanted.X, snapY ? snapped.Y : wanted.Y);
	}
}
