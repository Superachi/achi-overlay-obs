using System;
using System.Threading.Tasks;
using Godot;

public enum AuthState { Disconnected, LoggingIn, Connected, NeedsReconnect }

// The Twitch login of the user: one for the whole overlay (issue #31). Logs in with the
// device code flow, keeps the token in an ITokenStore and says in what state it is.
public partial class TwitchAuth : Node
{
	private static readonly Logger _log = Log.For("Twitch");

	// An hour, as Twitch asks.
	private const double CheckEverySeconds = 3600;

	private readonly ITokenStore _store;
	private TwitchToken _token;
	// Counts logins. Cancel and Disconnect move it on, so a login still waiting can tell it
	// has been ended, even if another one has started since.
	private int _attempt;
	// Whether a check is under way, so two never run at once: a refresh token works once.
	private bool _checking;

	// Godot needs a constructor without parameters.
	public TwitchAuth() { }

	public TwitchAuth(ITokenStore store)
	{
		_store = store;
	}

	public AuthState State { get; private set; } = AuthState.Disconnected;

	// Who is logged in, or "" when nobody is.
	public string Login => _token?.Login ?? "";

	// For calls to Twitch. Asked each time, as a renewal replaces the token.
	public string AccessToken => _token?.AccessToken ?? "";

	public string UserId => _token?.UserId ?? "";

	// What the login allows.
	public string[] Scopes => _token?.Scopes ?? [];

	// Checks the token now, for a caller that has just been refused. Renews it if it can.
	public void RecheckToken() => CheckToken();

	public event Action StateChanged;

	// Raised once per login, when Twitch has a code for the user to approve.
	public event Action<DeviceCode> CodeReady;

	public override void _Ready()
	{
		// Twitch requires checking the token when starting and every hour after.
		var hourly = new Timer { WaitTime = CheckEverySeconds, Autostart = true };
		hourly.Timeout += () =>
		{
			// A login that has to be redone is not asked about again.
			if (State == AuthState.Connected)
				CheckToken();
		};
		AddChild(hourly);

		_token = _store.Load();
		if (_token is not null)
			CheckToken();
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
			_log.Error("Twitch login failed: {Reason}", e.Message);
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
			_log.Warning("Twitch login: {Reason}", outcome.Message);
			Fail();
			return;
		}

		ValidationResult who = await TokenValidation.Validate(this, outcome.Grant.AccessToken);
		if (attempt != _attempt)
			return;

		if (who.Check != TokenCheck.Valid)
		{
			_log.Warning("Twitch login: could not tell whose account this is.");
			Fail();
			return;
		}

		_token = new TwitchToken(outcome.Grant.AccessToken, outcome.Grant.RefreshToken,
			outcome.Grant.Scopes, who.UserId, who.Login);
		_store.Save(_token);
		SetState(AuthState.Connected);
		_log.Info("Connected to Twitch as {Login}.", _token.Login);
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
		_log.Info("Disconnected from Twitch.");
	}
}
