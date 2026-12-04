using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

// Finds the words to highlight in a message.
public static class HighlightRules
{
	// Cuts the text into pieces, saying which of them match. "words" is as typed in the
	// settings: separated by commas or new
	// lines. Whole words only, in any capitals.
	public static IEnumerable<(string Text, bool Highlighted)> Split(string text, string words)
	{
		// Longest first, so "good game" wins over "good".
		string[] wanted = words.Split([',', '\n'], StringSplitOptions.RemoveEmptyEntries
				| StringSplitOptions.TrimEntries)
			.OrderByDescending(word => word.Length)
			.Select(Regex.Escape)
			.ToArray();

		if (wanted.Length == 0)
		{
			yield return (text, false);
			yield break;
		}

		// Not \b, which fails beside a word such as "!help" or "c++".
		string pattern = $@"(?<!\w)(?:{string.Join("|", wanted)})(?!\w)";
		int done = 0;
		foreach (Match match in Regex.Matches(text, pattern,
			RegexOptions.IgnoreCase | RegexOptions.CultureInvariant))
		{
			if (match.Index > done)
				yield return (text[done..match.Index], false);

			yield return (match.Value, true);
			done = match.Index + match.Length;
		}

		if (done < text.Length)
			yield return (text[done..], false);
	}
}
