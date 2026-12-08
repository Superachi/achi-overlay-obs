using System;

// Takes unwanted phrases out of a window title, such as "YouTube - ".
public static class TitleFilter
{
	// phrases holds one per line. Each is removed wherever it is, ignoring capitals and
	// used as typed, spaces included. What is left is trimmed.
	public static string Apply(string title, string phrases)
	{
		foreach (string line in phrases.Split('\n'))
		{
			string phrase = line.TrimEnd('\r');
			// A line of only spaces would take them all out.
			if (!string.IsNullOrWhiteSpace(phrase))
				title = title.Replace(phrase, "", StringComparison.OrdinalIgnoreCase);
		}

		return title.Trim();
	}
}
