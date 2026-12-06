// What a login gives us, as it is kept between sessions. Never log it.
public record TwitchToken(string AccessToken, string RefreshToken, string[] Scopes,
	string UserId, string Login);
