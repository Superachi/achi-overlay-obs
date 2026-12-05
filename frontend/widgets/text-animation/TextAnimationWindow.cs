// The linked window with the settings of one TextAnimation, for any widget. Listed
// among its settings, it is a button that opens them.
public static class TextAnimationWindow
{
	public static LinkedProperty Create(OverlayWidget widget, WidgetActions actions,
		TextAnimation animation, string label, string tooltip)
	{
		var window = new LinkedWindow($"{WidgetTitle.Of(widget.Name)} - {label}", () =>
		{
			var tab = new ConfigTab(label, TextAnimationRows.Create(widget, actions, animation));
			// There is no text area among them to be told about.
			return new ConfigPage(tab, _ => { }) { Visible = true };
		});
		return new LinkedProperty(label, window) { Tooltip = tooltip };
	}
}
