using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Godot;

// How a lookup of many accounts went: Refused is a rejected token.
public enum LookupResult { Answered, Refused, Failed }

// Looks up Twitch accounts (issue #31). EventSub asks for a channel by its number.
public static class TwitchUsers
{
	// The most accounts Twitch answers for in one request.
	public const int MostPerRequest = 100;

	// Avatars are asked for at this many pixels on a side: they are shown small.
	public const int AvatarPixels = 150;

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

	// The avatar of each user number, as the address of its picture, for at most
	// MostPerRequest numbers. A number Twitch doesn't know is missing from the answer.
	// Issue #89.
	public static async Task<(LookupResult Result, Dictionary<string, string> Urls)> AvatarUrls(
		Node host, IReadOnlyList<string> ids, string accessToken)
	{
		string query = string.Join('&', ids.Select(id => $"id={Uri.EscapeDataString(id)}"));
		HttpReply reply = await TwitchHttp.Send(host, $"https://api.twitch.tv/helix/users?{query}",
			HttpClient.Method.Get,
			[$"Authorization: Bearer {accessToken}", $"Client-Id: {TwitchApp.ClientId}"]);
		if (!reply.Sent || reply.Code is not (200 or 401))
			return (LookupResult.Failed, null);

		if (reply.Code == 401)
			return (LookupResult.Refused, null);

		try
		{
			using JsonDocument json = JsonDocument.Parse(reply.Body);
			var urls = new Dictionary<string, string>();
			foreach (JsonElement user in json.RootElement.GetProperty("data").EnumerateArray())
			{
				string id = user.GetProperty("id").GetString() ?? "";
				string url = user.GetProperty("profile_image_url").GetString() ?? "";
				if (id != "" && url != "")
					urls[id] = Resize(url);
			}

			return (LookupResult.Answered, urls);
		}
		catch (Exception e) when (e is JsonException or KeyNotFoundException
			or InvalidOperationException)
		{
			return (LookupResult.Failed, null);
		}
	}

	// ".../abc-profile_image-300x300.png" asked for at the avatar size instead.
	private static string Resize(string url)
	{
		return Regex.Replace(url, @"-\d+x\d+(\.\w+)$", $"-{AvatarPixels}x{AvatarPixels}$1");
	}
}
