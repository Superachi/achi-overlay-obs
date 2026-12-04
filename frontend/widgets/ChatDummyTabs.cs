using System.Linq;

// Placeholder tabs for the chat's config menu, until it has real options. The values
// do nothing, are not saved and have no undo.
public static class ChatDummyTabs
{
	public static ConfigTab[] Create()
	{
		return [
			new ConfigTab("Chat", [Text("Dummy text", "hello")], "What chat shows"),
			// Enough rows to need scrolling.
			new ConfigTab("Layout", Enumerable.Range(1, 30)
				.Select(number => Number($"Dummy {number}"))
				.ToArray(), "Size and placing"),
			new ConfigTab("Effects", [Number("Dummy A"), Number("Dummy B")], "How it looks"),
		];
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
