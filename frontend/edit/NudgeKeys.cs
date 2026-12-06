using Godot;

// Which keys move the selected widget, and by how much. Kept apart from EditMode so
// later keyboard features (such as scaling by key) can share the direction mapping.
public static class NudgeKeys
{
	// Pixels per step, without and with Shift held.
	public const float Step = 1;
	public const float BigStep = 10;

	// The direction a key pushes in, or zero if it is not a nudge key.
	public static Vector2I Direction(Key key)
	{
		return key switch
		{
			Key.W or Key.Up => Vector2I.Up,
			Key.S or Key.Down => Vector2I.Down,
			Key.A or Key.Left => Vector2I.Left,
			Key.D or Key.Right => Vector2I.Right,
			_ => Vector2I.Zero,
		};
	}

	public static bool IsNudgeKey(Key key) => Direction(key) != Vector2I.Zero;

	// The widget's new position after a step: on screen, in whole pixels.
	public static Vector2 Stepped(OverlayWidget widget, Vector2I direction, bool big)
	{
		return widget.KeepOnScreen(widget.Position + (Vector2)direction * (big ? BigStep : Step)).Round();
	}
}
