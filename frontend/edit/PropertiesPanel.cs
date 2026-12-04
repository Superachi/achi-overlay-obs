using System;
using Godot;

// A small panel next to a widget with its values, so changes are seen at once.
// Without room beside the widget, it opens at the mouse instead.
public partial class PropertiesPanel : FloatingPanel
{
	private const float Gap = 12;
	private readonly OverlayWidget _widget;

	// Godot needs a constructor without parameters.
	public PropertiesPanel() { }

	public PropertiesPanel(OverlayWidget widget, WidgetProperty[] properties, Func<bool> stillWanted,
		Func<Rect2> freeArea)
		: base(WidgetTitle.Of(widget.Name), stillWanted, freeArea)
	{
		_widget = widget;

		foreach (WidgetProperty property in properties)
			Rows.AddChild(PropertyRow.Create(property));
	}

	// Right of the widget, or left of it, or else by the mouse.
	protected override void Place()
	{
		Vector2 size = GetCombinedMinimumSize();
		Rect2 free = FreeArea();
		Rect2 bounds = _widget.Bounds;

		bool fitsRight = bounds.End.X + Gap + size.X <= free.End.X;
		bool fitsLeft = bounds.Position.X - Gap - size.X >= free.Position.X;

		Vector2 wanted;
		if (fitsRight)
			wanted = new Vector2(bounds.End.X + Gap, bounds.Position.Y);
		else if (fitsLeft)
			wanted = new Vector2(bounds.Position.X - Gap - size.X, bounds.Position.Y);
		else
			wanted = GetViewport().GetMousePosition();

		Position = wanted.Round();
		KeepInFreeArea();
		// Grow out of the corner nearest what we belong to.
		PivotOffset = new Vector2(!fitsRight && fitsLeft ? size.X : 0, 0);
	}
}
