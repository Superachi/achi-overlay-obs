// A widget's id as shown to people: "chat_1" becomes "Chat 1".
public static class WidgetTitle
{
	public static string Of(string id)
	{
		string words = id.Replace('_', ' ');
		return words.Length == 0 ? words : char.ToUpperInvariant(words[0]) + words[1..];
	}
}
