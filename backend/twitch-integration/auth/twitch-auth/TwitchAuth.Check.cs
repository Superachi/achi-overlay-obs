using System;
using System.Linq;

// The part of TwitchAuth that keeps the token working: checking it and renewing it.
public partial class TwitchAuth
{
	// Asks Twitch whether the token works, and renews it if it has run out. A login or
	// disconnect in the meantime wins: the answer is dropped.
	private async void CheckToken()
	{
		if (_token is null || _checking || State == AuthState.LoggingIn)
			return;

		_checking = true;
		int attempt = _attempt;
		try
		{
			UpkeepOutcome outcome = await TokenUpkeep.Check(this, _token, renewed =>
			{
				// At once: Twitch has used up the old refresh token.
				if (attempt != _attempt)
					return;

				_token = renewed;
				_store.Save(renewed);
			});
			if (!IsInstanceValid(this) || attempt != _attempt)
				return;

			_token = outcome.Token;
			Apply(outcome.Result);
		}
		catch (Exception e)
		{
			_log.Error("Twitch login check failed: {Reason}", e.Message);
		}
		finally
		{
			_checking = false;
		}
	}

	// A login from before a permission was added lacks it, and needs one more approval.
	private bool LacksScope()
	{
		foreach (string scope in TwitchApp.Scopes.Split(' '))
		{
			if (!_token.Scopes.Contains(scope))
				return true;
		}

		return false;
	}

	private void Apply(UpkeepResult result)
	{
		if ((result is UpkeepResult.Valid or UpkeepResult.Refreshed) && LacksScope())
		{
			_log.Warning("The Twitch login lacks a permission the overlay needs now. Connect again.");
			SetState(AuthState.NeedsReconnect);
			return;
		}

		switch (result)
		{
			case UpkeepResult.Valid:
				if (State != AuthState.Connected)
					_log.Info("Connected to Twitch as {Login}.", _token.Login);
				SetState(AuthState.Connected);
				break;
			case UpkeepResult.Refreshed:
				_log.Info("Renewed the Twitch login for {Login}.", _token.Login);
				SetState(AuthState.Connected);
				break;
			case UpkeepResult.Expired:
				// No message box: this can happen while streaming, and it would show on stream.
				_log.Warning("The Twitch login expired or was revoked. Connect again.");
				SetState(AuthState.NeedsReconnect);
				break;
			default:
				// Offline, say: it may well work once there is a connection.
				if (State == AuthState.Disconnected)
				{
					_log.Warning("Could not check the Twitch login. Assuming it still works.");
					SetState(AuthState.Connected);
				}
				break;
		}
	}
}
