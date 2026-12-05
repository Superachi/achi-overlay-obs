using System;

// Turns a raw Twitch IRC line into a ChatMessage.
//   @display-name=Ann;... :ann!ann@ann.tmi.twitch.tv PRIVMSG #channel :hi all
//   └─ tags (optional) ─┘ └──────── sender ────────┘ command └chan┘  └ text ┘
public static class IrcMessageParser
{
	// Tags look like "key=value;key=value".
	private static string ReadTag(string tags, string key)
	{
		foreach (string tag in tags.Split(';'))
		{
			if (tag.StartsWith(key + "="))
				return tag[(key.Length + 1)..];
		}

		return "";
	}

	// The "badges" tag looks like "broadcaster/1,subscriber/12".
	private static ChatRole ReadRole(string badges)
	{
		ChatRole role = ChatRole.None;

		foreach (string badge in badges.Split(','))
		{
			ChatRole found = badge.Split('/')[0] switch
			{
				"broadcaster" => ChatRole.Broadcaster,
				"moderator" => ChatRole.Moderator,
				"vip" => ChatRole.Vip,
				// A channel's first subscribers get "founder" instead of "subscriber".
				"subscriber" or "founder" => ChatRole.Subscriber,
				_ => ChatRole.None,
			};

			if (found > role)
				role = found;
		}

		return role;
	}

	// "/me waves" arrives as "\u0001ACTION waves\u0001".
	private static string RemoveActionMarkers(string text)
	{
		const string start = "\u0001ACTION ";

		if (text.StartsWith(start, StringComparison.Ordinal))
			return text[start.Length..].TrimEnd('\u0001');

		return text;
	}

	// Returns null for lines that aren't chat messages.
	public static ChatMessage Parse(string line)
	{
		string tags = "";
		if (line.StartsWith('@'))
		{
			int tagsEnd = line.IndexOf(' ');
			if (tagsEnd < 0)
				return null;

			tags = line[1..tagsEnd];
			line = line[(tagsEnd + 1)..];
		}

		// At most 4 parts, so spaces in the message text are kept.
		string[] parts = line.Split(' ', 4);
		if (parts.Length < 4 || parts[1] != "PRIVMSG")
			return null;

		string sender = parts[0];
		int nameEnd = sender.IndexOf('!');
		if (!sender.StartsWith(':') || nameEnd < 0)
			return null;

		// The display name has the user's capitalization, but can be empty.
		string username = ReadTag(tags, "display-name");
		if (username == "")
			username = sender[1..nameEnd];

		string text = parts[3].StartsWith(':') ? parts[3][1..] : parts[3];
		return new ChatMessage(username, RemoveActionMarkers(text),
			ReadTag(tags, "color"), ReadRole(ReadTag(tags, "badges")),
			TwitchEmotes.Parse(ReadTag(tags, "emotes")));
	}
}
