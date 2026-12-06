using System.Text.Json;

// Turns an EventSub notification into a StreamEvent.
public static class StreamEventParser
{
	private const string Anonymous = "Anonymous";

	// Null for a type it does not know. Throws JsonException for text that is not JSON.
	public static StreamEvent Parse(string type, string json)
	{
		using JsonDocument doc = JsonDocument.Parse(json);
		JsonElement e = doc.RootElement;

		return type switch
		{
			"channel.follow" => new FollowEvent(Text(e, "user_name")),
			"channel.subscribe" => new SubEvent(Text(e, "user_name"), Text(e, "tier"),
				Bool(e, "is_gift")),
			"channel.subscription.message" => new ResubEvent(Text(e, "user_name"),
				Text(e, "tier"), Number(e, "cumulative_months"), MessageText(e)),
			"channel.subscription.gift" => new GiftSubEvent(Sender(e), Text(e, "tier"),
				Number(e, "total")),
			"channel.cheer" => new CheerEvent(Sender(e), Number(e, "bits"), Text(e, "message")),
			"channel.raid" => new RaidEvent(Text(e, "from_broadcaster_user_name"),
				Number(e, "viewers")),
			_ => null,
		};
	}

	// Anonymous gifters and cheerers come with no name, or with is_anonymous set.
	private static string Sender(JsonElement e) =>
		Bool(e, "is_anonymous") || Text(e, "user_name") == "" ? Anonymous : Text(e, "user_name");

	// The resub message is an object: {"text": "...", "emotes": [...]}.
	private static string MessageText(JsonElement e) =>
		e.TryGetProperty("message", out JsonElement m) && m.ValueKind == JsonValueKind.Object
			? Text(m, "text")
			: "";

	// A missing or null field reads as empty, so one odd event does not lose the rest.
	private static string Text(JsonElement e, string name) =>
		e.TryGetProperty(name, out JsonElement v) && v.ValueKind == JsonValueKind.String
			? v.GetString() ?? ""
			: "";

	private static int Number(JsonElement e, string name) =>
		e.TryGetProperty(name, out JsonElement v) && v.ValueKind == JsonValueKind.Number
			&& v.TryGetInt32(out int n) ? n : 0;

	private static bool Bool(JsonElement e, string name) =>
		e.TryGetProperty(name, out JsonElement v) && v.ValueKind == JsonValueKind.True;
}
