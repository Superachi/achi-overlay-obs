// The box around each message: its looks, and how it comes and goes.
public static class ChatCardTab
{
	public static ConfigGroup[] Create(ChatWidget widget, WidgetActions actions)
	{
		return [
			new ConfigGroup(null, [
				ChatRows.Colour(widget, actions, "The colour of the box around each message.",
					ChatStyle.PropertyName.CardColor, ChatStyle.DefaultCardColor),
				ChatRows.Fraction(widget, actions, "Transparency",
					"How see-through each message's box is. 1 is invisible.",
					ChatStyle.PropertyName.CardTransparency, ChatStyle.DefaultCardTransparency),
			]),
			new ConfigGroup("Time to live", [
				TimeToLive(widget, actions),
			]),
			new ConfigGroup("Enter", [
				.. MotionRows.Create(widget, actions, widget.Style.Enter, "Slide from",
					withSound: false),
				.. ChatSoundRows.Enter(widget, actions),
			]),
			new ConfigGroup("Leave",
				MotionRows.Create(widget, actions, widget.Style.Leave, "Slide to", withSound: false)),
		];
	}

	// No slider: previewing a short time would remove messages for good.
	private static NumberProperty TimeToLive(ChatWidget widget, WidgetActions actions)
	{
		ChatStyle style = widget.Style;
		return new NumberProperty("Seconds (0 is forever)", 0, ChatStyle.MaxTimeToLive, 1,
			() => style.TimeToLive,
			(value, scrolled) => actions.SetSetting(widget, style, ChatStyle.PropertyName.TimeToLive,
				(float)value, scrolled),
			Reset: 0)
		{
			Tooltip = "How long a message stays before it disappears.",
		};
	}
}
