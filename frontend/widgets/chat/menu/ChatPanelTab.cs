// The chat as a whole: its channel, how messages flow, and the box behind them.
public static class ChatPanelTab
{
	public static ConfigGroup[] Create(ChatWidget widget, WidgetActions actions)
	{
		return [
			new ConfigGroup(null, [actions.ChannelProperty()]),
			new ConfigGroup("Flow", [
				MaxMessages(widget, actions),
				Scrolling(widget, actions),
				LeavingCards(widget, actions),
			]),
			new ConfigGroup("Background", [
				ChatRows.Colour(widget, actions, "The colour of the box behind all messages.",
					ChatStyle.PropertyName.BackgroundColor, ChatStyle.DefaultBackgroundColor),
				ChatRows.Fraction(widget, actions, "Transparency",
					"How see-through that box is. At 1 you don't see it at all.",
					ChatStyle.PropertyName.BackgroundTransparency, reset: 1),
				ChatRows.Fraction(widget, actions, "Dim", "Darkens that box. 1 is black.",
					ChatStyle.PropertyName.BackgroundDim, reset: 0),
			]),
		];
	}

	// No slider: previewing a low number would remove messages for good.
	private static NumberProperty MaxMessages(ChatWidget widget, WidgetActions actions)
	{
		ChatStyle style = widget.Style;
		return new NumberProperty("Max messages", ChatStyle.MinMessages, ChatStyle.MostMessages, 1,
			() => style.MaxMessages,
			(value, scrolled) => actions.SetSetting(widget, style, ChatStyle.PropertyName.MaxMessages,
				(int)value, scrolled),
			Reset: ChatStyle.DefaultMaxMessages)
		{
			Tooltip = "The most messages on screen. Older ones leave to make room.",
		};
	}

	private static ChoiceProperty Scrolling(ChatWidget widget, WidgetActions actions)
	{
		ChatStyle style = widget.Style;
		return new ChoiceProperty("Scrolling", ["Instant", "Smooth"],
			() => style.SmoothScrolling ? 1 : 0,
			choice => actions.SetSetting(widget, style, ChatStyle.PropertyName.SmoothScrolling,
				choice == 1), Reset: 0)
		{
			Tooltip = "Whether older messages jump up or glide up when a new one arrives.",
		};
	}

	private static ChoiceProperty LeavingCards(ChatWidget widget, WidgetActions actions)
	{
		ChatStyle style = widget.Style;
		return new ChoiceProperty("Leaving cards", ["Move along", "Stay in place"],
			() => style.LeavingStaysPut ? 1 : 0,
			choice => actions.SetSetting(widget, style, ChatStyle.PropertyName.LeavingStaysPut,
				choice == 1), Reset: 0)
		{
			Tooltip = "Whether a disappearing message moves with the others or stays where it is.",
		};
	}
}
