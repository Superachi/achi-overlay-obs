using Godot;

// Mirrors what it holds around its middle, for a widget's flips: hold a Surface in one, and
// its image, mask, gradient and corners flip together. Keep text outside it.
public partial class FlipHolder : Control
{
	public FlipHolder()
	{
		MouseFilter = MouseFilterEnum.Ignore;
		Resized += () => PivotOffset = Size / 2;
	}

	public void Mirror(bool horizontally, bool vertically)
	{
		// The pivot is set here too: Resized may have fired before the holder was in place,
		// which would leave the pivot at the corner and mirror the box out of its bounds.
		PivotOffset = Size / 2;
		Scale = new Vector2(horizontally ? -1 : 1, vertically ? -1 : 1);
	}
}
