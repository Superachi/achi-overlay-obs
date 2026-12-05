using System;
using Godot;

// A widget's title in the list, on while selected. Dragging it starts Godot's drag and
// drop with the widget as its data, which LayerDropArea takes.
public partial class LayerTitle : ToggleButton
{
	// Godot needs a constructor without parameters.
	public LayerTitle() { }

	public LayerTitle(OverlayWidget widget, Action onSelect, Action<Vector2> onMenu)
		// A click on the selected one keeps it selected, so both states select.
		: base(new MenuEntry(WidgetTitle.Of(widget.Name)), _ => onSelect(), hasDot: false)
	{
		Button.Alignment = HorizontalAlignment.Left;
		Button.GuiInput += @event =>
		{
			if (@event is InputEventMouseButton { ButtonIndex: MouseButton.Right, Pressed: true } click)
				onMenu(click.GlobalPosition);
		};
		Button.SetDragForwarding(Callable.From((Vector2 _) =>
		{
			Button.SetDragPreview(new Label { Text = Button.Text });
			return Variant.From(widget);
		}), default, default);
	}
}
