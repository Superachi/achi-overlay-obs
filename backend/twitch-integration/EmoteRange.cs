using System;
using System.Collections.Generic;
using System.Text;

// An emote in a message, whatever it came from (issue #27). Start and Length count
// Unicode characters, not C# chars. Key names the emote's picture on disk, so it has to
// differ per provider and be safe in a file name; Url is where to download it.
public record EmoteRange(int Start, int Length, string Key, string Url)
{
	// Cuts the text into pieces: plain text (Emote null), and the word of each emote.
	// "emotes" has to be in order and not overlapping; any beyond the text are ignored.
	public static IEnumerable<(string Text, EmoteRange Emote)> Split(string text,
		IReadOnlyList<EmoteRange> emotes)
	{
		// Where each Unicode character starts in the string, and where the last one ends.
		var starts = new List<int>();
		int at = 0;
		foreach (Rune rune in text.EnumerateRunes())
		{
			starts.Add(at);
			at += rune.Utf16SequenceLength;
		}

		starts.Add(at);
		int done = 0;
		foreach (EmoteRange emote in emotes)
		{
			if (emote.Start + emote.Length >= starts.Count)
				break;

			int from = starts[emote.Start];
			int to = starts[emote.Start + emote.Length];
			if (from > done)
				yield return (text[done..from], null);

			yield return (text[from..to], emote);
			done = to;
		}

		if (done < text.Length)
			yield return (text[done..], null);
	}
}
