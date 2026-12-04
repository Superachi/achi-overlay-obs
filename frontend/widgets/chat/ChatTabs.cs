using Godot;

// The pages of the chat's config menu.
public static class ChatTabs
{
	public static ConfigTab[] Create(ChatWidget widget, WidgetActions actions)
	{
		return [
			new ConfigTab("Panel", Panel(widget, actions), "The chat as a whole"),
			// These two get their settings in later steps of the spec.
			new ConfigTab("Message card", [], "The box around each message"),
			new ConfigTab("Message content", [], "What is in the box"),
			new ConfigTab("All", All(widget, actions), "Everything in this widget together"),
		];
	}

	private static ConfigGroup[] Panel(ChatWidget widget, WidgetActions actions)
	{
		return [
			new ConfigGroup(null, [new ButtonProperty("Send test message", widget.SendTestMessage)]),
			new ConfigGroup(null, [actions.ChannelProperty()]),
			new ConfigGroup("Flow", [MaxMessages(widget, actions)]),
			new ConfigGroup("Background", [
				Background(widget, actions, "Transparency",
					ChatStyle.PropertyName.BackgroundTransparency, reset: 1),
				Background(widget, actions, "Dim", ChatStyle.PropertyName.BackgroundDim, reset: 0),
			]),
		];
	}

	private static ConfigGroup[] All(ChatWidget widget, WidgetActions actions)
	{
		return [
			new ConfigGroup("Size", [actions.ScaleProperty(widget), .. actions.SizeProperties(widget)]),
			new ConfigGroup("Effects", [
				.. actions.TransparencyProperties(widget),
				actions.DimProperty(widget),
			]),
		];
	}

	// A number from 0 to 1 about the box behind the messages.
	private static NumberProperty Background(ChatWidget widget, WidgetActions actions,
		string label, StringName property, float reset)
	{
		ChatStyle style = widget.Style;
		return new NumberProperty(label, 0, 1, 0.01,
			() => style.Get(property).AsSingle(),
			(value, scrolled) => actions.SetSetting(widget, style, property, (float)value, scrolled),
			Reset: reset, Preview: value => style.Set(property, (float)value));
	}

	// No slider: previewing a low number would remove messages for good.
	private static NumberProperty MaxMessages(ChatWidget widget, WidgetActions actions)
	{
		ChatStyle style = widget.Style;
		return new NumberProperty("Max messages", ChatStyle.MinMessages, ChatStyle.MostMessages, 1,
			() => style.MaxMessages,
			(value, scrolled) => actions.SetSetting(widget, style, ChatStyle.PropertyName.MaxMessages,
				(int)value, scrolled),
			Reset: ChatStyle.DefaultMaxMessages);
	}
}
