// The linked window with how the chat's cards come and go.
public static class ChatMotionWindow
{
	public static LinkedProperty Create(ChatWidget widget, WidgetActions actions)
	{
		var window = new LinkedWindow($"{WidgetTitle.Of(widget.Name)} - Motion",
			() => Page(widget, actions));
		return new LinkedProperty("Motion", window)
		{
			Tooltip = "How messages come in and go away, in a window of its own.",
		};
	}

	private static ConfigPage Page(ChatWidget widget, WidgetActions actions)
	{
		var tab = new ConfigTab("Motion", [
			new ConfigGroup("Enter", MotionRows.Create(widget, actions, widget.Style.Enter,
				"Slide from", withSound: false)),
			new ConfigGroup("Leave", MotionRows.Create(widget, actions, widget.Style.Leave,
				"Slide to", withSound: false)),
		]);
		// There is no text area among them to be told about.
		return new ConfigPage(tab, _ => { }) { Visible = true };
	}
}
