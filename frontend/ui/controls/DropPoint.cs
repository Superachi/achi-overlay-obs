using Godot;

// Where files were just dropped on the window, in canvas coordinates.
public static class DropPoint
{
	// The screen position is asked for directly, because the game gets no mouse
	// movement while a file is dragged over it.
	public static Vector2 In(Node node)
	{
		Vector2 inWindow = DisplayServer.MouseGetPosition() - node.GetWindow().Position;
		return node.GetViewport().GetFinalTransform().AffineInverse() * inWindow;
	}
}
