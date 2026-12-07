using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

// Makes up a chat message, to try the looks of chat without waiting for one.
public static class ChatTestMessage
{
	private const int MaxWords = 20;

	private static readonly string[] Names = [
        "Achi", "StreamerMan", "MrStreamer", "12345", "BrashCandiboot", "PinguinYay1", "Tier3Sub",
        "TheOneWithAVeryLongName", "BarryStanton", "Squid", "Mouse", "Pikachu", "Brobot", "Moobot",
    ];

	private static readonly string[] Words = [
		"hello", "there", "chat", "what", "a", "great", "stream", "today", "lol", "GG",
		"how", "are", "you", "that", "was", "close", "again", "please", "wow", "nice",
        "uwu", "cool", "doing", "u", "noob", "clap", "bravo", "chad", "chud", "pog",
    ];

	// Twitch's own, for trying emotes. The last one is animated.
	private static readonly (string Word, string Id)[] Emotes = [
		("Kappa", "25"), ("LUL", "425618"), ("PogChamp", "305954156"),
		("DinoDance", "emotesv2_dcd06b30a5c24f6eb871e8f5edbd44f7"),
	];

	// One word in this many is an emote.
	private const int EmoteOdds = 8;

	// With the given text, or else a made-up one.
	public static ChatMessage Create(string typed = null)
	{
		string text = typed ?? MakeText();
		return new ChatMessage(Pick(Names), text, RandomColor(),
			Pick(Enum.GetValues<ChatRole>()), FindEmotes(text));
	}

	private static string MakeText()
	{
		// Short messages as often as long ones that wrap.
		int length = Random.Shared.Next(1, MaxWords + 1);
		return string.Join(" ", Enumerable.Range(0, length).Select(_ =>
			Random.Shared.Next(EmoteOdds) == 0 ? Pick(Emotes).Word : Pick(Words)));
	}

	// Twitch says where the emotes are; here the words above are looked for.
	private static List<EmoteRange> FindEmotes(string text)
	{
		var found = new List<EmoteRange>();
		// Where the next word starts, in Unicode characters.
		int start = 0;
		foreach (string word in text.Split(' '))
		{
			int length = word.EnumerateRunes().Count();
			foreach ((string emote, string id) in Emotes)
			{
				if (word == emote)
					found.Add(TwitchEmotes.Create(id, start, length));
			}

			start += length + 1;
		}

		return found;
	}

	// Sometimes empty, as for a user who never picked a colour.
	private static string RandomColor()
	{
		if (Random.Shared.Next(4) == 0)
			return "";

		return $"#{Random.Shared.Next(0x1000000):X6}";
	}

	private static T Pick<T>(T[] options)
	{
		return options[Random.Shared.Next(options.Length)];
	}
}
