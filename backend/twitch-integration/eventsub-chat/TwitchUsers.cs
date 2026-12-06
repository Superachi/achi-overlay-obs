using System;
using System.Text.Json;
using System.Threading.Tasks;
using Godot;

// Looks up Twitch accounts (issue #31). EventSub asks for a channel by its number.
public static class TwitchUsers
{
	// The user ID of a login name, "" when there is no such account, and null when there was
	// no usable answer (offline, or the token was refused).
	public static async Task<string> IdOf(Node host, string login, string accessToken)
	{
		HttpReply reply = await TwitchHttp.Send(host,
			$"https://api.twitch.tv/helix/users?login={Uri.EscapeDataString(login)}",
			HttpClient.Method.Get,
			[$"Authorization: Bearer {accessToken}", $"Client-Id: {TwitchApp.ClientId}"]);
		if (!reply.Sent || reply.Code != 200)
			return null;

		try
		{
			using JsonDocument json = JsonDocument.Parse(reply.Body);
			JsonElement data = json.RootElement.GetProperty("data");
			return data.GetArrayLength() == 0 ? "" : data[0].GetProperty("id").GetString() ?? "";
		}
		catch (Exception e) when (e is JsonException or System.Collections.Generic.KeyNotFoundException
			or InvalidOperationException)
		{
			return null;
		}
	}
}
