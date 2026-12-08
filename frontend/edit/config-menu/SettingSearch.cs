using System;
using System.Linq;

// Whether a setting is one that is searched for.
public static class SettingSearch
{
	// Every word has to be part of the group's title or the setting's name.
	public static bool Matches(string search, string groupTitle, string label)
	{
		// Asked for every setting, every frame: don't build strings for nothing.
		if (search == "")
			return true;

		string text = Normalize($"{groupTitle} {label}");
		return Normalize(search).Split(' ', StringSplitOptions.RemoveEmptyEntries)
			.All(text.Contains);
	}

	// Without capitals, and with one spelling of colour.
	private static string Normalize(string text)
	{
		return text.ToLowerInvariant().Replace("colour", "color");
	}
}
