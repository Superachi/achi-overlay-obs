// Made-up and typed messages, to try the looks.
public static class ChatTestTab
{
	public static ConfigGroup[] Create(ChatWidget widget)
	{
		return [
			new ConfigGroup(null, [
				new ButtonProperty("Send test message", widget.SendTestMessage)
				{
					Tooltip = "Adds a made-up message, to see how your chat looks.",
				},
				AutoTest(widget),
			]),
			new ConfigGroup("Your own message", [
				new TextProperty("Message", () => widget.TypedTestText,
					text => widget.TypedTestText = text)
				{
					Tooltip = "What to send. Kappa, LUL, PogChamp and DinoDance show as emotes.",
				},
				new ButtonProperty("Send typed message", widget.SendTypedTestMessage)
				{
					Tooltip = "Adds your message from a made-up viewer, in this chat only.",
				},
			]),
		];
	}

	// Not a setting of the chat's looks, so there is nothing to save or undo.
	private static NumberProperty AutoTest(ChatWidget widget)
	{
		return new NumberProperty("Test message every X seconds (0 is off)",
			0, ChatWidget.MaxTestInterval, 0.1,
			() => widget.TestInterval, (value, _) => widget.TestInterval = value,
			Reset: 0, Preview: value => widget.TestInterval = value)
		{
			Tooltip = "Keeps adding made-up messages. Turns off when the app restarts.",
		};
	}
}
