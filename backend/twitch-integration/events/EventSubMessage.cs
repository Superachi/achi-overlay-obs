using System;
using System.Collections.Generic;
using System.Text.Json;

public enum EventSubMessageType { Unknown, Welcome, Keepalive, Notification, Reconnect, Revocation }

// One message from Twitch's EventSub WebSocket, with only what is used. Only the fields of
// its own kind are set.
public record EventSubMessage(EventSubMessageType Type)
{
	// Welcome and Reconnect.
	public string SessionId { get; init; } = "";
	// Welcome: how long Twitch may be quiet before the connection counts as lost.
	public int KeepaliveSeconds { get; init; }
	// Reconnect: where to connect next, used as it is.
	public string ReconnectUrl { get; init; } = "";
	// Notification and Revocation: for example "channel.follow".
	public string SubscriptionType { get; init; } = "";
	// Notification: the event as JSON text.
	public string EventJson { get; init; } = "";
	// Revocation: why, for example "authorization_revoked".
	public string Status { get; init; } = "";

	// Unknown if it can't be read, so a surprise from Twitch never throws.
	public static EventSubMessage Parse(string json)
	{
		try
		{
			using JsonDocument document = JsonDocument.Parse(json);
			JsonElement root = document.RootElement;
			JsonElement metadata = root.GetProperty("metadata");
			JsonElement payload = root.GetProperty("payload");

			switch (metadata.GetProperty("message_type").GetString())
			{
				case "session_welcome":
					JsonElement welcome = payload.GetProperty("session");
					return new EventSubMessage(EventSubMessageType.Welcome)
					{
						SessionId = welcome.GetProperty("id").GetString() ?? "",
						KeepaliveSeconds = welcome.GetProperty("keepalive_timeout_seconds").GetInt32(),
					};
				case "session_keepalive":
					return new EventSubMessage(EventSubMessageType.Keepalive);
				case "notification":
					return new EventSubMessage(EventSubMessageType.Notification)
					{
						SubscriptionType = metadata.GetProperty("subscription_type").GetString() ?? "",
						EventJson = payload.GetProperty("event").GetRawText(),
					};
				case "session_reconnect":
					return new EventSubMessage(EventSubMessageType.Reconnect)
					{
						ReconnectUrl = payload.GetProperty("session").GetProperty("reconnect_url")
							.GetString() ?? "",
					};
				case "revocation":
					JsonElement subscription = payload.GetProperty("subscription");
					return new EventSubMessage(EventSubMessageType.Revocation)
					{
						SubscriptionType = subscription.GetProperty("type").GetString() ?? "",
						Status = subscription.GetProperty("status").GetString() ?? "",
					};
				default:
					return new EventSubMessage(EventSubMessageType.Unknown);
			}
		}
		catch (Exception e) when (e is JsonException or KeyNotFoundException or InvalidOperationException)
		{
			return new EventSubMessage(EventSubMessageType.Unknown);
		}
	}
}
