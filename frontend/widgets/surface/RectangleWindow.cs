using Godot;

// The linked window with the settings of one RectangleStyle, for any widget (issue #43).
// Listed among its settings, it is a button that opens them, so a widget with a box
// needs one row instead of all of the box's.
public static class RectangleWindow
{
	// defaults is what reset gives. The window has the same tabs as RectangleRows.Tabs.
	public static LinkedProperty Create(OverlayWidget widget, WidgetActions actions,
		RectangleStyle style, string label, string tooltip, RectangleStyle defaults = null)
	{
		var window = new LinkedWindow($"{WidgetTitle.Of(widget.Name)} - {label}", () =>
		{
			var rows = new VBoxContainer
			{
				SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
				SizeFlagsVertical = Control.SizeFlags.ExpandFill,
			};
			// There is no text area among the rows to be told about.
			_ = new ConfigTabBar(rows, RectangleRows.Tabs(widget, actions, style, defaults), 8, _ => { });
			return rows;
		});
		return new LinkedProperty(label, window) { Tooltip = tooltip };
	}
}
