using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

// Makes up a chat message, to try the looks of chat without waiting for one.
public static class ChatTestMessage
{
	private const int MaxWords = 40;

	private static readonly string[] Names = [
		"Ann", "pixel_pete", "SomeoneNew", "xX_Lurker_Xx", "mira",
		"TheOneWithAVeryLongName", "bob42", "Quokka",
	];

	private static readonly string[] Words = [
		"hello", "there", "chat", "what", "a", "great", "stream", "today", "lol", "GG",
		"how", "are", "you", "that", "was", "close", "again", "please", "wow", "nice",
	];

	// Twitch's own, for trying emotes. The last one is animated.
	private static readonly (string Word, string Id)[] Emotes = [
		("Kappa", "25"), ("LUL", "425618"), ("PogChamp", "305954156"),
		("DinoDance", "emotesv2_dcd06b30a5c24f6eb871e8f5edbd44f7"),
	];

	// One word in this many is an emote.
	private const int EmoteOdds = 8;

	public static ChatMessage Create()
	{
		// Short messages as often as long ones that wrap.
		int length = Random.Shared.Next(1, MaxWords + 1);
		var words = new string[length];
		var emotes = new List<EmoteRange>();
		// Where the next word starts. All are ASCII, so chars count as characters.
		int start = 0;
		for (int i = 0; i < length; i++)
		{
			if (Random.Shared.Next(EmoteOdds) == 0)
			{
				(string word, string id) = Pick(Emotes);
				words[i] = word;
				emotes.Add(TwitchEmotes.Create(id, start, word.Length));
			}
			else
			{
				words[i] = Pick(Words);
			}

			start += words[i].Length + 1;
		}

		return new ChatMessage(Pick(Names), string.Join(" ", words), RandomColor(),
			Pick(Enum.GetValues<ChatRole>()), emotes);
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
