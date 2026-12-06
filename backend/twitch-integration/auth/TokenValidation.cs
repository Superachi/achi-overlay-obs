using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;
using Godot;

public enum TokenCheck { Valid, Invalid, Unknown }

// Who the token belongs to. Set only when the check came back Valid.
public record ValidationResult(TokenCheck Check, string UserId = "", string Login = "");

// Asks Twitch whether an access token still works, and who it belongs to.
public static class TokenValidation
{
	private const string Url = "https://id.twitch.tv/oauth2/validate";

	public static async Task<ValidationResult> Validate(Node host, string accessToken)
	{
		HttpReply reply = await TwitchHttp.Send(host, Url, HttpClient.Method.Get,
			[$"Authorization: OAuth {accessToken}"]);

		// No answer or a server error says nothing about the token.
		if (!reply.Sent)
			return new ValidationResult(TokenCheck.Unknown);

		if (reply.Code == 401)
			return new ValidationResult(TokenCheck.Invalid);

		if (reply.Code != 200)
			return new ValidationResult(TokenCheck.Unknown);

		try
		{
			using JsonDocument json = JsonDocument.Parse(reply.Body);
			JsonElement root = json.RootElement;
			return new ValidationResult(TokenCheck.Valid,
				root.GetProperty("user_id").GetString(), root.GetProperty("login").GetString());
		}
		catch (Exception e) when (e is JsonException or KeyNotFoundException or InvalidOperationException)
		{
			return new ValidationResult(TokenCheck.Unknown);
		}
	}
}
