// The pages of the chat's config menu. Each but the small last one has a file of its own.
public static class ChatTabs
{
	public static ConfigTab[] Create(ChatWidget widget, WidgetActions actions)
	{
		return [
			new ConfigTab("Panel", ChatPanelTab.Create(widget, actions), "The chat as a whole"),
			new ConfigTab("Message card", ChatCardTab.Create(widget, actions), "The box around each message"),
			new ConfigTab("Message content", ChatContentTab.Create(widget, actions, widget.Style), "What is in the box"),
			new ConfigTab("Widget", Widget(widget, actions), "Everything in this widget together"),
			new ConfigTab("Test", ChatTestTab.Create(widget.Tester), "Made-up messages, to try the looks"),
		];
	}

	// Also for other widgets that show chat.
	public static ConfigGroup[] Widget(BoxWidget widget, WidgetActions actions)
	{
		return [
			new ConfigGroup("Size", [actions.ScaleProperty(widget), .. actions.SizeProperties(widget)]),
			new ConfigGroup("Effects", [
				.. actions.TransparencyProperties(widget),
				actions.DimProperty(widget),
			]),
		];
	}
}
