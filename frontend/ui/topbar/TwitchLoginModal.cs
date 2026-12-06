using Godot;

// Shows the code for the Twitch login while the user approves it in the browser.
// It closes by itself when the login ends, and closing it ends the login.
public static class TwitchLoginModal
{
	private const int CodeFontSize = 36;

	public static void Open(Node host, TwitchAuth auth, DeviceCode code)
	{
		// A modal that is already open would swallow this one, leaving the login unseen.
		if (Modal.IsOpen)
		{
			auth.Cancel();
			return;
		}

		Modal modal = null;
		var open = new ActionButton(new MenuEntry("Open Twitch", () => OS.ShellOpen(code.VerificationUri),
			Tooltip: "Open the page where you approve the login"));
		var copy = new ActionButton(new MenuEntry("Copy code", () => DisplayServer.ClipboardSet(code.UserCode)));
		var cancel = new ActionButton(new MenuEntry("Cancel", () => modal.Close()));

		modal = new Modal("Connect Twitch", CreateContent(code), open, copy, cancel);

		// Closed by any way: stop waiting. A login that has finished ignores this.
		modal.Closing += auth.Cancel;

		void CloseWhenDone()
		{
			if (auth.State != AuthState.LoggingIn)
				modal.Close();
		}

		auth.StateChanged += CloseWhenDone;
		modal.Closing += () => auth.StateChanged -= CloseWhenDone;

		host.AddChild(modal);
		// Opened for them: the page already has the code filled in.
		OS.ShellOpen(code.VerificationUri);
	}

	private static VBoxContainer CreateContent(DeviceCode code)
	{
		var content = new VBoxContainer();
		content.AddChild(new Label
		{
			Text = "Approve the login on the Twitch page that just opened. " +
				"If it asks for a code, enter this one:",
			AutowrapMode = TextServer.AutowrapMode.WordSmart,
		});

		var codeLabel = new Label
		{
			Text = code.UserCode,
			HorizontalAlignment = HorizontalAlignment.Center,
		};
		codeLabel.AddThemeFontSizeOverride("font_size", CodeFontSize);
		content.AddChild(codeLabel);
		return content;
	}
}
