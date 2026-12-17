// A widget's id as shown to people: "chat_1" becomes "Chat 1".
public static class WidgetTitle
{
	// Widgets still being shaped: their title says so. The id stays as it is, as layouts store it.
	private const string PngTuber = "pngtuber";

	public static string Of(string id)
	{
		if (id.StartsWith(PngTuber))
		{
			return $"PNGTuber (Beta){id[PngTuber.Length..].Replace('_', ' ')}";
		}

		string words = id.Replace('_', ' ');
		return words.Length == 0 ? words : char.ToUpperInvariant(words[0]) + words[1..];
	}
}
