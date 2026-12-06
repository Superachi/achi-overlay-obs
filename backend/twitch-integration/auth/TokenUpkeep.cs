using System;
using System.Threading.Tasks;
using Godot;

// Valid: it works. Refreshed: it had run out and a new one was fetched. Expired: it can't be
// renewed, so the user has to log in again. Unknown: Twitch couldn't be asked, so nothing
// is known (offline, say).
public enum UpkeepResult { Valid, Refreshed, Expired, Unknown }

// Token is the one to go on with: after a refresh the new one, otherwise the same.
public record UpkeepOutcome(UpkeepResult Result, TwitchToken Token);

// Checks that a token still works, and renews it when it has run out.
public static class TokenUpkeep
{
	// onRenewed is called with a renewed token as soon as there is one, so the caller can keep
	// it at once: Twitch has used up the old refresh token, and the new one is the only copy.
	public static async Task<UpkeepOutcome> Check(Node host, TwitchToken token,
		Action<TwitchToken> onRenewed)
	{
		ValidationResult validation = await TokenValidation.Validate(host, token.AccessToken);
		if (validation.Check == TokenCheck.Valid)
			return new UpkeepOutcome(UpkeepResult.Valid, token);

		if (validation.Check == TokenCheck.Unknown)
			return new UpkeepOutcome(UpkeepResult.Unknown, token);

		RefreshOutcome refresh = await TokenRefresh.Refresh(host, token.RefreshToken);
		if (refresh.Result == RefreshResult.Rejected)
			return new UpkeepOutcome(UpkeepResult.Expired, token);

		if (refresh.Result == RefreshResult.Unknown)
			return new UpkeepOutcome(UpkeepResult.Unknown, token);

		TokenGrant grant = refresh.Grant;
		TwitchToken renewed = token with
		{
			AccessToken = grant.AccessToken,
			RefreshToken = grant.RefreshToken,
			Scopes = grant.Scopes,
		};
		onRenewed(renewed);

		// Checked once more, also that it is still the same account.
		validation = await TokenValidation.Validate(host, renewed.AccessToken);
		if (validation.Check == TokenCheck.Valid && validation.UserId == token.UserId)
			return new UpkeepOutcome(UpkeepResult.Refreshed, renewed);

		if (validation.Check == TokenCheck.Unknown)
			return new UpkeepOutcome(UpkeepResult.Unknown, renewed);

		return new UpkeepOutcome(UpkeepResult.Expired, renewed);
	}
}
