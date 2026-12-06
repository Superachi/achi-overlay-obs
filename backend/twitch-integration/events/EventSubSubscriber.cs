using System;
using System.Text.Json;
using System.Threading.Tasks;
using Godot;

// Created: Twitch accepted it. AlreadyThere: it existed (409). TokenRejected: the token is
// no good (401). Refused: Twitch said no (a permission is missing, or the request is wrong).
// Failed: no answer or an unexpected one, worth trying again later.
public enum SubscribeResult { Created, AlreadyThere, TokenRejected, Refused, Failed }

// Asks Twitch to send one kind of event to an open EventSub WebSocket.
public static class EventSubSubscriber
{
	private const string Url = "https://api.twitch.tv/helix/eventsub/subscriptions";

	// The reason is Twitch's own message, never anything secret.
	public static Task<(SubscribeResult Result, string Reason, string Id)> Subscribe(Node host,
		EventSubTopic topic, string sessionId, string accessToken, string userId)
	{
		return Subscribe(host, topic.Type, topic.Version, topic.Condition(userId), sessionId,
			accessToken);
	}

	// For a topic whose condition depends on more than the user, such as chat.
	public static async Task<(SubscribeResult Result, string Reason, string Id)> Subscribe(Node host,
		string type, string version, System.Collections.Generic.Dictionary<string, string> condition,
		string sessionId, string accessToken)
	{
		string body = JsonSerializer.Serialize(new
		{
			type,
			version,
			condition,
			transport = new { method = "websocket", session_id = sessionId },
		});

		HttpReply reply = await TwitchHttp.Send(host, Url, HttpClient.Method.Post,
			[
				$"Authorization: Bearer {accessToken}",
				$"Client-Id: {TwitchApp.ClientId}",
				"Content-Type: application/json",
			], body);

		if (!reply.Sent)
			return (SubscribeResult.Failed, reply.Body, "");

		return reply.Code switch
		{
			202 => (SubscribeResult.Created, "", ReadId(reply.Body)),
			409 => (SubscribeResult.AlreadyThere, "", ""),
			401 => (SubscribeResult.TokenRejected, ReadMessage(reply.Body), ""),
			// Bad request, or the token lacks a permission: asking again won't help.
			400 or 403 => (SubscribeResult.Refused, ReadMessage(reply.Body), ""),
			_ => (SubscribeResult.Failed, $"status {reply.Code}: {ReadMessage(reply.Body)}", ""),
		};
	}

	// Ends a subscription, so it stops counting against Twitch's limits. True when done.
	public static async Task<bool> Delete(Node host, string id, string accessToken)
	{
		HttpReply reply = await TwitchHttp.Send(host,
			$"{Url}?id={Uri.EscapeDataString(id)}", HttpClient.Method.Delete,
			[$"Authorization: Bearer {accessToken}", $"Client-Id: {TwitchApp.ClientId}"]);
		return reply.Sent && reply.Code == 204;
	}

	// A created subscription answers {"data":[{"id":"...", ...}], ...}.
	private static string ReadId(string body)
	{
		try
		{
			using JsonDocument json = JsonDocument.Parse(body);
			return json.RootElement.GetProperty("data")[0].GetProperty("id").GetString() ?? "";
		}
		catch (Exception e) when (e is JsonException or System.Collections.Generic.KeyNotFoundException
			or InvalidOperationException or ArgumentOutOfRangeException)
		{
			return "";
		}
	}

	// Twitch's errors look like {"error":"Forbidden","status":403,"message":"..."}.
	private static string ReadMessage(string body)
	{
		try
		{
			using JsonDocument json = JsonDocument.Parse(body);
			return json.RootElement.GetProperty("message").GetString() ?? "";
		}
		catch (Exception e) when (e is JsonException or System.Collections.Generic.KeyNotFoundException
			or InvalidOperationException)
		{
			return "an answer that could not be read";
		}
	}
}
