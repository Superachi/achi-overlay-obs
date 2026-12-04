using System;
using System.Linq;

// Placeholder tabs for the chat's config menu, until it has real options. The values
// do nothing, are not saved and have no undo. The test message button is real.
public static class ChatDummyTabs
{
	public static ConfigTab[] Create(Action sendTestMessage)
	{
		return [
			new ConfigTab("Chat", [
				new ConfigGroup(null, [new ButtonProperty("Send test message", sendTestMessage)]),
				new ConfigGroup("Dummy source", [
					Text("Dummy text", "hello") with { Multiline = true },
					// Below the text box, to see it move along.
					Number("Dummy below"),
				]),
			], "What chat shows"),
			// Enough rows to need scrolling.
			new ConfigTab("Layout", [
				new ConfigGroup("Long names", [
					Number("Message background transparency"),
					Number("How long a message stays on screen before it fades away"),
				]),
				new ConfigGroup("Dummy group A", Numbers(1, 3)),
				new ConfigGroup("Dummy group B", Numbers(4, 12)),
			], "Size and placing"),
			new ConfigTab("Effects", [
				new ConfigGroup("Dummy effects", [Number("Dummy A"), Number("Dummy B")]),
			], "How it looks"),
		];
	}

	private static NumberProperty[] Numbers(int first, int count)
	{
		return Enumerable.Range(first, count).Select(number => Number($"Dummy {number}")).ToArray();
	}

	private static NumberProperty Number(string label)
	{
		double value = 0.5;
		return new NumberProperty(label, 0, 1, 0.01, () => value, (next, _) => value = next,
			Reset: 0.5, Preview: next => value = next);
	}

	private static TextProperty Text(string label, string value)
	{
		return new TextProperty(label, () => value, next => value = next);
	}
}
