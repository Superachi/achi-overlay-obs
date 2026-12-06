using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Godot;

// What Twitch gives for the user to approve: show UserCode, send them to VerificationUri.
public record DeviceCode(string Code, string UserCode, string VerificationUri, int ExpiresIn,
	int Interval);

// What an approved login gives.
public record TokenGrant(string AccessToken, string RefreshToken, string[] Scopes);

// How a login ended. Grant is set when it worked, Message says why when it didn't.
public record LoginOutcome(TokenGrant Grant, string Message = "");

// Twitch's device code flow: ask for a code, let the user approve it in a browser, and
// poll until Twitch hands over the token.
public static class DeviceCodeLogin
{
	private const string DeviceUrl = "https://id.twitch.tv/oauth2/device";
	private const string TokenUrl = "https://id.twitch.tv/oauth2/token";
	private const string GrantType = "urn:ietf:params:oauth:grant-type:device_code";
	private const string Pending = "authorization_pending";
	// Where the user may be sent. The address comes from a reply, so it is checked.
	private const string AllowedAddress = "https://www.twitch.tv/";

	// Null if Twitch didn't answer with a usable code.
	public static async Task<DeviceCode> Request(Node host)
	{
		HttpReply reply = await TwitchHttp.PostForm(host, DeviceUrl,
			TwitchHttp.Form(("client_id", TwitchApp.ClientId), ("scopes", TwitchApp.Scopes)));
		if (!reply.Sent || reply.Code != 200)
		{
			Log.Warning($"Twitch login: no code ({Describe(reply)}).");
			return null;
		}

		try
		{
			using JsonDocument json = JsonDocument.Parse(reply.Body);
			JsonElement root = json.RootElement;
			var code = new DeviceCode(root.GetProperty("device_code").GetString(),
				root.GetProperty("user_code").GetString(),
				root.GetProperty("verification_uri").GetString(),
				root.GetProperty("expires_in").GetInt32(),
				root.GetProperty("interval").GetInt32());

			if (!code.VerificationUri.StartsWith(AllowedAddress))
			{
				Log.Warning("Twitch login: the page to approve on is not a Twitch address.");
				return null;
			}

			return code;
		}
		catch (Exception e) when (e is JsonException or KeyNotFoundException or InvalidOperationException)
		{
			Log.Warning("Twitch login: the answer for a code could not be read.");
			return null;
		}
	}

	// Asks again every Interval seconds until approved, refused, expired or cancelled.
	public static async Task<LoginOutcome> Poll(Node host, DeviceCode code, Func<bool> isCancelled)
	{
		ulong end = Time.GetTicksMsec() + (ulong)code.ExpiresIn * 1000;
		double wait = Math.Max(code.Interval, 1);

		while (Time.GetTicksMsec() < end)
		{
			await host.ToSignal(host.GetTree().CreateTimer(wait), SceneTreeTimer.SignalName.Timeout);
			if (!GodotObject.IsInstanceValid(host) || isCancelled())
				return new LoginOutcome(null, "Cancelled.");

			HttpReply reply = await TwitchHttp.PostForm(host, TokenUrl, TwitchHttp.Form(
				("client_id", TwitchApp.ClientId), ("scopes", TwitchApp.Scopes),
				("device_code", code.Code), ("grant_type", GrantType)));

			// No answer is not a refusal: try again next time.
			if (!reply.Sent)
				continue;

			if (reply.Code == 200)
				return Read(reply.Body);

			string message = ReadMessage(reply.Body);
			if (message != Pending)
				return new LoginOutcome(null, $"Twitch said: {message}");
		}

		return new LoginOutcome(null, "The code expired.");
	}

	private static LoginOutcome Read(string body)
	{
		try
		{
			using JsonDocument json = JsonDocument.Parse(body);
			JsonElement root = json.RootElement;
			string[] scopes = root.GetProperty("scope").EnumerateArray()
				.Select(scope => scope.GetString()).ToArray();
			return new LoginOutcome(new TokenGrant(root.GetProperty("access_token").GetString(),
				root.GetProperty("refresh_token").GetString(), scopes));
		}
		catch (Exception e) when (e is JsonException or KeyNotFoundException or InvalidOperationException)
		{
			return new LoginOutcome(null, "The token could not be read.");
		}
	}

	// Twitch's errors look like {"status":400,"message":"authorization_pending"}.
	private static string ReadMessage(string body)
	{
		try
		{
			using JsonDocument json = JsonDocument.Parse(body);
			return json.RootElement.GetProperty("message").GetString() ?? "";
		}
		catch (Exception e) when (e is JsonException or KeyNotFoundException or InvalidOperationException)
		{
			return "an answer that could not be read";
		}
	}

	// For the log: never the body, which may hold a token.
	private static string Describe(HttpReply reply)
	{
		return reply.Sent ? $"status {reply.Code}" : reply.Body;
	}
}
