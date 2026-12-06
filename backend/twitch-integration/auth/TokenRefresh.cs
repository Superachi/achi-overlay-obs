using System.Threading.Tasks;
using Godot;

public enum RefreshResult { Refreshed, Rejected, Unknown }

// Set only when Result is Refreshed. Its refresh token replaces the old one, which Twitch
// has used up: keep it before doing anything else.
public record RefreshOutcome(RefreshResult Result, TokenGrant Grant = null);

// Trades a refresh token for a new access token, without asking the user again. A public
// client needs no secret for this.
public static class TokenRefresh
{
	private const string Url = "https://id.twitch.tv/oauth2/token";

	public static async Task<RefreshOutcome> Refresh(Node host, string refreshToken)
	{
		HttpReply reply = await TwitchHttp.PostForm(host, Url, TwitchHttp.Form(
			("grant_type", "refresh_token"), ("refresh_token", refreshToken),
			("client_id", TwitchApp.ClientId)));

		// No answer says nothing about the token: try again later.
		if (!reply.Sent)
			return new RefreshOutcome(RefreshResult.Unknown);

		if (reply.Code == 200)
		{
			TokenGrant grant = TokenGrantReader.Read(reply.Body);
			return grant is null
				? new RefreshOutcome(RefreshResult.Unknown)
				: new RefreshOutcome(RefreshResult.Refreshed, grant);
		}

		// Twitch's own pages show a bad refresh token as 400, and say 401 is possible: either
		// way the user has to log in again. Other codes, such as 5xx, are not the token's fault.
		if (reply.Code is 400 or 401)
			return new RefreshOutcome(RefreshResult.Rejected);

		return new RefreshOutcome(RefreshResult.Unknown);
	}
}
