using Godot;

// A widget with guide lines in edit mode that can be dragged, which change a setting.
public interface IGuideDraggable
{
	// The drag of the guide at the mouse, or null if the mouse isn't on one.
	WidgetDrag GuideDragAt(Vector2 mouse);
}
