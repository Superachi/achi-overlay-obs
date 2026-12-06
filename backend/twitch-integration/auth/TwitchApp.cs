// The Twitch app this overlay logs in with (issue #31).
public static class TwitchApp
{
	// Public: Twitch says a client ID "can be embedded in a web page's source". The app is
	// a Public client, so there is no secret. Don't share this ID with other applications.
	public const string ClientId = "supxzmdd0130napuhlgs7szx4vbn0f";

	// What the login asks the user to allow: reading followers, subscriptions, bits and chat.
	// Raids need no scope.
	public const string Scopes =
		"moderator:read:followers channel:read:subscriptions bits:read user:read:chat";
}
