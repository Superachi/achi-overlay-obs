// The linked window with how a chat widget's messages come and go.
public static class ChatMotionWindow
{
	public static LinkedProperty Create(OverlayWidget widget, WidgetActions actions,
		ChatStyle style)
	{
		var window = new LinkedWindow($"{WidgetTitle.Of(widget.Name)} - Motion",
			() => Page(widget, actions, style));
		return new LinkedProperty("Motion", window)
		{
			Tooltip = "How messages come in and go away, in a window of its own.",
		};
	}

	private static ConfigPage Page(OverlayWidget widget, WidgetActions actions, ChatStyle style)
	{
		var tab = new ConfigTab("Motion", [
			new ConfigGroup("Enter", MotionRows.Create(widget, actions, style.Enter,
				"Slide from", withSound: false)),
			new ConfigGroup("Leave", MotionRows.Create(widget, actions, style.Leave,
				"Slide to", withSound: false)),
		]);
		// There is no text area among them to be told about.
		return new ConfigPage(tab, _ => { }) { Visible = true };
	}
}
