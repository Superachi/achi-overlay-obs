// Made-up messages, to try the looks.
public static class ChatTestTab
{
	public static ConfigGroup[] Create(ChatWidget widget)
	{
		return [
			new ConfigGroup(null, [
				new ButtonProperty("Send test message", widget.SendTestMessage),
				AutoTest(widget),
			]),
		];
	}

	// Not a setting of the chat's looks, so there is nothing to save or undo.
	private static NumberProperty AutoTest(ChatWidget widget)
	{
		return new NumberProperty("Test message every X seconds (0 is off)",
			0, ChatWidget.MaxTestInterval, 0.1,
			() => widget.TestInterval, (value, _) => widget.TestInterval = value,
			Reset: 0, Preview: value => widget.TestInterval = value);
	}
}
