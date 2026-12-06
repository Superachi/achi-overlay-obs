using System;
using System.Threading.Tasks;
using Godot;

public enum AuthState { Disconnected, LoggingIn, Connected, NeedsReconnect }

// The Twitch login of the user: one for the whole overlay (issue #31). Logs in with the
// device code flow, keeps the token in an ITokenStore and says in what state it is.
public partial class TwitchAuth : Node
{
	private readonly ITokenStore _store;
	private TwitchToken _token;
	// Counts logins. Cancel and Disconnect move it on, so a login still waiting can tell it
	// has been ended, even if another one has started since.
	private int _attempt;

	// Godot needs a constructor without parameters.
	public TwitchAuth() { }

	public TwitchAuth(ITokenStore store)
	{
		_store = store;
	}

	public AuthState State { get; private set; } = AuthState.Disconnected;

	// Who is logged in, or "" when nobody is.
	public string Login => _token?.Login ?? "";

	public event Action StateChanged;

	// Raised once per login, when Twitch has a code for the user to approve.
	public event Action<DeviceCode> CodeReady;

	public override void _Ready()
	{
		Restore();
	}

	// Takes the kept login back, if it still works.
	private async void Restore()
	{
		_token = _store.Load();
		if (_token is null)
			return;

		ValidationResult result = await TokenValidation.Validate(this, _token.AccessToken);
		if (!IsInstanceValid(this) || State != AuthState.Disconnected)
			return;

		switch (result.Check)
		{
			case TokenCheck.Valid:
				SetState(AuthState.Connected);
				Log.Info($"Connected to Twitch as {_token.Login}.");
				break;
			case TokenCheck.Invalid:
				// Refreshing comes later (issue #31, iteration 3).
				SetState(AuthState.NeedsReconnect);
				Log.Warning("The Twitch login has expired. Connect again.");
				break;
			default:
				// Offline, say: it may well work once there is a connection.
				SetState(AuthState.Connected);
				Log.Warning("Could not check the Twitch login. Assuming it still works.");
				break;
		}
	}

	private void SetState(AuthState state)
	{
		if (state == State)
			return;

		State = state;
		StateChanged?.Invoke();
	}

	public async void StartLogin()
	{
		if (State == AuthState.LoggingIn)
			return;

		int attempt = ++_attempt;
		SetState(AuthState.LoggingIn);
		try
		{
			await RunLogin(attempt);
		}
		catch (Exception e)
		{
			// The login must never leave the button stuck on "Connecting".
			Log.Error($"Twitch login failed: {e.Message}");
			if (attempt == _attempt)
				Fail();
		}
	}

	private async Task RunLogin(int attempt)
	{
		DeviceCode code = await DeviceCodeLogin.Request(this);
		if (attempt != _attempt)
			return;

		if (code is null)
		{
			Fail();
			return;
		}

		CodeReady?.Invoke(code);
		LoginOutcome outcome = await DeviceCodeLogin.Poll(this, code, () => attempt != _attempt);
		if (attempt != _attempt)
			return;

		if (outcome.Grant is null)
		{
			Log.Warning($"Twitch login: {outcome.Message}");
			Fail();
			return;
		}

		ValidationResult who = await TokenValidation.Validate(this, outcome.Grant.AccessToken);
		if (attempt != _attempt)
			return;

		if (who.Check != TokenCheck.Valid)
		{
			Log.Warning("Twitch login: could not tell whose account this is.");
			Fail();
			return;
		}

		_token = new TwitchToken(outcome.Grant.AccessToken, outcome.Grant.RefreshToken,
			outcome.Grant.Scopes, who.UserId, who.Login);
		_store.Save(_token);
		SetState(AuthState.Connected);
		Log.Info($"Connected to Twitch as {_token.Login}.");
	}

	// Back to where it was before the login started.
	private void Fail()
	{
		SetState(_token is null ? AuthState.Disconnected : AuthState.NeedsReconnect);
	}

	// Ends a login that is waiting for the user.
	public void Cancel()
	{
		if (State != AuthState.LoggingIn)
			return;

		_attempt++;
		Fail();
	}

	public void Disconnect()
	{
		_attempt++;
		_token = null;
		_store.Delete();
		SetState(AuthState.Disconnected);
		Log.Info("Disconnected from Twitch.");
	}
}
