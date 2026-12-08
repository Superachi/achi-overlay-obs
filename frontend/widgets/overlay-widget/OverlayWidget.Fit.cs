using Godot;

// For widgets as big as their content. Shrinking one that hangs off the screen moves
// it back into reach, but only for as long as it has to: grown again, such as by
// undo, it returns to where it was.
public abstract partial class OverlayWidget
{
	// Where it was moved to, if it was, and where it came from.
	private Vector2? _pushedTo;
	private Vector2 _pushedFrom;
	// The scale it had then.
	private Vector2 _pushedScale;

	// Where it belongs, which is what gets saved. Moving or scaling it ends the push.
	private Vector2 ChosenPosition =>
		_pushedTo is Vector2 pushed && Position.IsEqualApprox(pushed)
			&& Scale.IsEqualApprox(_pushedScale) ? _pushedFrom : Position;

	// Gives the widget a new size, keeping it on the screen.
	protected void FitTo(Vector2 size)
	{
		Vector2 chosen = ChosenPosition;
		Size = size;
		// There is no screen to keep it on before this.
		if (!IsInsideTree())
			return;

		Vector2 kept = KeepOnScreen(chosen);
		_pushedFrom = chosen;
		_pushedTo = kept == chosen ? null : kept;
		_pushedScale = Scale;
		Position = kept;
	}
}
