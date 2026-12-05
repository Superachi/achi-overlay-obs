using System;
using System.Collections.Generic;
using System.Linq;

// Twitch's emotes, channel ones too: reading where they are in a message, and where to
// download them. No login needed (issue #27).
public static class TwitchEmotes
{
	// "default" gives a GIF for an animated emote and a PNG for a still one.
	private const string Url = "https://static-cdn.jtvnw.net/emoticons/v2/{0}/default/dark/3.0";

	public static EmoteRange Create(string id, int start, int length)
	{
		return new EmoteRange(start, length, $"twitch_{id}", string.Format(Url, id));
	}

	// The "emotes" tag looks like "25:0-4,12-16/1902:6-10": per emote its id, and the
	// first and last character of every place it is used. For "/me" messages these
	// count from after the "ACTION" marker.
	public static EmoteRange[] Parse(string tag)
	{
		var found = new List<EmoteRange>();
		foreach (string emote in tag.Split('/', StringSplitOptions.RemoveEmptyEntries))
		{
			string[] parts = emote.Split(':');
			// The id goes into a file name and a URL.
			if (parts.Length != 2 || !IsId(parts[0]))
				continue;

			foreach (string place in parts[1].Split(','))
			{
				string[] ends = place.Split('-');
				if (ends.Length == 2 && int.TryParse(ends[0], out int first)
					&& int.TryParse(ends[1], out int last) && first >= 0 && last >= first)
					found.Add(Create(parts[0], first, last - first + 1));
			}
		}

		// In order, and none that overlaps the one before.
		int end = 0;
		var ordered = new List<EmoteRange>();
		foreach (EmoteRange range in found.OrderBy(range => range.Start))
		{
			if (range.Start < end)
				continue;

			ordered.Add(range);
			end = range.Start + range.Length;
		}

		return ordered.ToArray();
	}

	private static bool IsId(string id)
	{
		return id.Length > 0 && id.All(c => char.IsAsciiLetterOrDigit(c) || c == '_');
	}
}
