using System.Linq;
using Godot;

// Which panel is on top. Panels sharing a parent are drawn, and given input, in
// the order of their siblings: the last one is in front.
public abstract partial class FloatingPanel
{
	// The panel that was clicked comes to the front. In _Input, as the controls on
	// us keep their clicks to themselves.
	public override void _Input(InputEvent @event)
	{
		if (@event is not InputEventMouseButton { Pressed: true, ButtonIndex:
			MouseButton.Left or MouseButton.Right or MouseButton.Middle })
			return;

		// The control under the mouse, so a menu over us doesn't count as us.
		Control hovered = GetViewport().GuiGetHoveredControl();
		if (hovered is not null && (hovered == this || IsAncestorOf(hovered)))
			MoveToFront();
	}

	// Escape that nothing else wanted, such as a box being typed in. The front
	// panel is asked first.
	public override void _UnhandledKeyInput(InputEvent @event)
	{
		// One that is fading out leaves it to the next.
		if (IsClosing || !@event.IsActionPressed("ui_cancel"))
			return;

		GetViewport().SetInputAsHandled();
		Close();
	}

	// Whether any panel is at that point of the screen.
	public static bool Covers(SceneTree tree, Vector2 point)
	{
		return tree.GetNodesInGroup(Group).OfType<FloatingPanel>()
			.Any(panel => !panel.IsUnseen && panel.GetGlobalRect().HasPoint(point));
	}

	// Whether a panel in front of the one the control is on is over that point.
	public static bool Hides(Control control, Vector2 point)
	{
		FloatingPanel own = Around(control);
		return own is not null && own.GetParent().GetChildren().Skip(own.GetIndex() + 1)
			.OfType<FloatingPanel>()
			.Any(panel => !panel.IsClosing && !panel.IsUnseen && panel.GetGlobalRect().HasPoint(point));
	}

	// The panel the node is on, or is, or null.
	protected static FloatingPanel Around(Node node)
	{
		while (node is not (null or FloatingPanel))
			node = node.GetParent();

		return (FloatingPanel)node;
	}
}
