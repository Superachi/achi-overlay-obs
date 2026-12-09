// Made-up and typed messages, to try a chat widget.
public static class ChatTestTab
{
	public static ConfigGroup[] Create(ChatTester tester)
	{
		return [
			new ConfigGroup(null, [
				new ButtonProperty("Send test message", tester.Send)
				{
					Tooltip = "Adds a made-up message, to see how it looks.",
				},
				AutoTest(tester),
			]),
			new ConfigGroup("Your own message", [
				new TextProperty("Message", () => tester.TypedText, text => tester.TypedText = text)
				{
					Tooltip = "What to send. Kappa, LUL, PogChamp and DinoDance show as emotes.",
				},
				new ButtonProperty("Send typed message", tester.SendTyped)
				{
					Tooltip = "Adds your message from a made-up viewer, in this widget only.",
				},
			]),
		];
	}

	// Not a setting of the widget's looks, so there is nothing to save or undo.
	private static NumberProperty AutoTest(ChatTester tester)
	{
		return new NumberProperty("Test message every X seconds (0 is off)",
			0, ChatTester.MaxInterval, 0.1,
			() => tester.Interval, (value, _) => tester.Interval = value,
			Reset: 0, Preview: value => tester.Interval = value)
		{
			Tooltip = "Keeps adding made-up messages. Turns off when the app restarts.",
		};
	}
}
