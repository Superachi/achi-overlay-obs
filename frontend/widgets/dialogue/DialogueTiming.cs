using System;
using System.Linq;

// How long a message stays in the dialogue box, from its length.
public static class DialogueTiming
{
	// An emote is one letter, however long its word.
	public static int Letters(ChatMessage message)
	{
		return EmoteRange.Split(message.Text, message.Emotes)
			.Sum(part => part.Emote is null ? part.Text.EnumerateRunes().Count() : 1);
	}

	// Base plus a time per letter, kept between min and max. Should min be above max,
	// max wins.
	public static double Seconds(int letters, double baseTime, double perLetter, double min,
		double max)
	{
		return Math.Min(Math.Max(baseTime + letters * perLetter, min), max);
	}
}
