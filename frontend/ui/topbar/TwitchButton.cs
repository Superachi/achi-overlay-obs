using Godot;

// The top bar's button for the Twitch login: it connects, and once connected it asks
// whether to disconnect. Its text shows the state.
public static class TwitchButton
{
	public static ActionButton Create(Node host, TwitchAuth auth)
	{
		var button = new ActionButton(new MenuEntry("Connect Twitch", () => Press(host, auth),
			Tooltip: "Log in to Twitch, to read your channel's follows, subs, bits and raids"));

		// A cancelled login falls back to it too, which is no news.
		AuthState before = AuthState.Disconnected;

		void Refresh()
		{
			if (auth.State == AuthState.NeedsReconnect && before is not (AuthState.NeedsReconnect or AuthState.LoggingIn))
				TellReconnect(host, auth);

			before = auth.State;
			button.Disabled = auth.State == AuthState.LoggingIn;
			button.Text = auth.State switch
			{
				AuthState.LoggingIn => "Connecting...",
				AuthState.Connected => $"Connected as {auth.Login}",
				AuthState.NeedsReconnect => "Reconnect Twitch",
				_ => "Connect Twitch",
			};
		}

		void ShowCode(DeviceCode code) => TwitchLoginModal.Open(host, auth, code);

		auth.StateChanged += Refresh;
		auth.CodeReady += ShowCode;
		button.TreeExited += () =>
		{
			auth.StateChanged -= Refresh;
			auth.CodeReady -= ShowCode;
		};

		// The login may have been restored before the button existed.
		Refresh();
		return button;
	}

	// A pop-up, not a modal: this can happen while streaming.
	private static void TellReconnect(Node host, TwitchAuth auth)
	{
		Notifications.Warning("Twitch login",
			$"The login for {auth.Login} expired, was revoked, or needs a new permission. Chat keeps working.",
			new NotificationAction("Reconnect", () => host.AddChild(ReconnectChoice(auth))));
	}

	// The login no longer works: connect again, or forget it.
	private static Modal ReconnectChoice(TwitchAuth auth)
	{
		Modal modal = null;
		var cancel = new ActionButton(new MenuEntry("Cancel", () => modal.Close()));
		var forget = new ActionButton(new MenuEntry("Disconnect", () =>
		{
			modal.Close();
			auth.Disconnect();
		}, Tooltip: "Forget the login"));
		var reconnect = new ActionButton(new MenuEntry("Reconnect", () =>
		{
			// The login window can't open while this one is still fading out: it would
			// take the login for blocked, and cancel it.
			modal.TreeExited += auth.StartLogin;
			modal.Close();
		}));

		modal = new Modal("Reconnect Twitch",
			$"The login for {auth.Login} expired, was revoked, or needs a new permission. " +
			"Connect again, or forget the login. Chat keeps working.",
			cancel, forget, reconnect);
		return modal;
	}

	private static void Press(Node host, TwitchAuth auth)
	{
		if (auth.State == AuthState.NeedsReconnect)
		{
			host.AddChild(ReconnectChoice(auth));
			return;
		}

		if (auth.State != AuthState.Connected)
		{
			auth.StartLogin();
			return;
		}

		host.AddChild(Modal.Confirm("Disconnect Twitch",
			$"The overlay will forget the login for {auth.Login}. Chat keeps working. " +
			"You can connect again at any time.", "Disconnect", auth.Disconnect));
	}
}
