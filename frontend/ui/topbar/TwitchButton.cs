using Godot;

// The top bar's button for the Twitch login: it connects, and once connected it asks
// whether to disconnect. Its text shows the state.
public static class TwitchButton
{
	public static ActionButton Create(Node host, TwitchAuth auth)
	{
		var button = new ActionButton(new MenuEntry("Connect Twitch", () => Press(host, auth),
			Tooltip: "Log in to Twitch, to read your channel's follows, subs, bits and raids"));

		void Refresh()
		{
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

	private static void Press(Node host, TwitchAuth auth)
	{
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
