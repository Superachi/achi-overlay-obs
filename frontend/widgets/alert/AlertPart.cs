using Godot;

// One part of an alert: the image or the text. The container places this node, and
// motions move Mover inside it, so each part can move on its own.
public partial class AlertPart : Control
{
	public Control Mover { get; } = new() { MouseFilter = MouseFilterEnum.Ignore };

	public AlertPart()
	{
		MouseFilter = MouseFilterEnum.Ignore;
		SizeFlagsHorizontal = SizeFlags.ShrinkCenter;
		SizeFlagsVertical = SizeFlags.ShrinkCenter;
		AddChild(Mover);
	}

	// Takes the size of what is in it.
	public void Fit(Vector2 size)
	{
		CustomMinimumSize = size;
		Mover.Size = size;
	}
}
