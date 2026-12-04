using System;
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

	public static ChatMessage Create()
	{
		// Short messages as often as long ones that wrap.
		int length = Random.Shared.Next(1, MaxWords + 1);
		string text = string.Join(" ", Enumerable.Range(0, length).Select(_ => Pick(Words)));

		return new ChatMessage(Pick(Names), text, RandomColor(), Pick(Enum.GetValues<ChatRole>()));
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
