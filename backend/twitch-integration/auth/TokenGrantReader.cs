using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

// Reads the token Twitch sends after a login and after a refresh.
public static class TokenGrantReader
{
	// Null if the answer isn't a token. The scopes come as a list, but a lone string is
	// accepted too, as some of Twitch's own examples show.
	public static TokenGrant Read(string body)
	{
		try
		{
			using JsonDocument json = JsonDocument.Parse(body);
			JsonElement root = json.RootElement;
			JsonElement scope = root.GetProperty("scope");
			string[] scopes = scope.ValueKind == JsonValueKind.Array
				? scope.EnumerateArray().Select(item => item.GetString()).ToArray()
				: (scope.GetString() ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries);

			string access = root.GetProperty("access_token").GetString();
			string refresh = root.GetProperty("refresh_token").GetString();
			if (string.IsNullOrEmpty(access) || string.IsNullOrEmpty(refresh))
				return null;

			return new TokenGrant(access, refresh, scopes);
		}
		catch (Exception e) when (e is JsonException or KeyNotFoundException or InvalidOperationException)
		{
			return null;
		}
	}
}
