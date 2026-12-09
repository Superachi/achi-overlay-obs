using System.Collections.Generic;
using System.Text;
using System.Text.Json;

// Turns the event of "channel.chat.message" into a ChatMessage (issue #31).
//   message.text       the whole text
//   message.fragments  the text cut into "text", "emote", "cheermote" and "mention" parts
//   badges             [{"set_id": "moderator", ...}]
public static class EventSubChatParser
{
	// Which channel the message was sent in, lower case; "" if it does not say.
	public static string ChannelOf(string json)
	{
		using JsonDocument doc = JsonDocument.Parse(json);
		return Text(doc.RootElement, "broadcaster_user_login");
	}

	// Throws JsonException for text that is not JSON.
	public static ChatMessage Parse(string json)
	{
		using JsonDocument doc = JsonDocument.Parse(json);
		JsonElement e = doc.RootElement;

		string name = Text(e, "chatter_user_name");
		if (name == "")
			name = Text(e, "chatter_user_login");

		string text = "";
		var emotes = new List<EmoteRange>();
		if (e.TryGetProperty("message", out JsonElement message) && message.ValueKind == JsonValueKind.Object)
			text = ReadFragments(message, emotes);

		return new ChatMessage(name, text, Text(e, "color"), ReadRole(e), emotes,
			Text(e, "chatter_user_id"));
	}

	// The text is the parts joined. An emote's place is counted in Unicode characters, as
	// EmoteRange wants.
	private static string ReadFragments(JsonElement message, List<EmoteRange> emotes)
	{
		if (!message.TryGetProperty("fragments", out JsonElement fragments)
			|| fragments.ValueKind != JsonValueKind.Array)
			return Text(message, "text");

		var text = new StringBuilder();
		int characters = 0;
		foreach (JsonElement fragment in fragments.EnumerateArray())
		{
			string part = Text(fragment, "text");
			if (Text(fragment, "type") == "emote"
				&& fragment.TryGetProperty("emote", out JsonElement emote)
				&& emote.ValueKind == JsonValueKind.Object)
			{
				string id = Text(emote, "id");
				if (id != "")
					emotes.Add(TwitchEmotes.Create(id, characters, CountCharacters(part)));
			}

			text.Append(part);
			characters += CountCharacters(part);
		}

		return text.ToString();
	}

	private static int CountCharacters(string text)
	{
		int count = 0;
		foreach (Rune _ in text.EnumerateRunes())
			count++;
		return count;
	}

	private static ChatRole ReadRole(JsonElement e)
	{
		ChatRole role = ChatRole.None;
		if (!e.TryGetProperty("badges", out JsonElement badges) || badges.ValueKind != JsonValueKind.Array)
			return role;

		foreach (JsonElement badge in badges.EnumerateArray())
		{
			ChatRole found = ChatRoles.FromBadge(Text(badge, "set_id"));
			if (found > role)
				role = found;
		}

		return role;
	}

	private static string Text(JsonElement e, string name) =>
		e.TryGetProperty(name, out JsonElement v) && v.ValueKind == JsonValueKind.String
			? v.GetString() ?? ""
			: "";
}
