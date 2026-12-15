using Godot;
using System;

public partial class Main : Node
{
	private static readonly Logger _log = Log.For("Chat");
	private static readonly Logger _appLog = Log.For(Log.DefaultCategory);

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		// Before any UI is made.
		Palette.Apply(ThemeDB.GetProjectTheme());
		AddChild(new FocusGlow());
		AppConfig config = ConfigLoader.Load();
		LogSettings.Start(config.Log);
		Notifications.LoadShowPopups(config.Notifications.ShowPopups);
		_appLog.Info("Started version {AppVersion}, exported: {Exported}",
			AppVersion.Number, AppVersion.IsExport);
		if (AppVersion.Number == "")
			_appLog.Warning("No version is set in the project settings");

		// The user's Twitch login, for reading their channel's events (issue #31).
		var auth = new TwitchAuth(new PlainFileTokenStore());
		AddChild(auth);
		// Listens for that channel's follows, subs, bits and raids while logged in.
		var events = new EventSubSource(auth);
		AddChild(events);
		AddChild(new StreamEventLogger(events));

		// Chat comes through EventSub while logged in, and through IRC otherwise.
		var chatSource = new SwitchingChatSource(new AnonymousIrcChatSource(),
			new EventSubChatSource(auth, events), events, auth);
		AddChild(chatSource);
		var channel = new TwitchChannel(chatSource, config.Twitch.Channel);
		AddChild(channel);

		// Before the widgets that play through it.
		AddChild(new Sounds());
		// Reads the chosen microphone for the widgets that ask (issue #92).
		var microphone = new Microphone(config.Microphone.Device);
		AddChild(microphone);
		AddChild(new EmoteCache());
		AddChild(new AvatarCache(auth));

		// Tells drop zones what is being dragged over them.
		AddChild(new FileDrag());

		// Every chat widget listens, also one that is added later as a copy.
		ChildEnteredTree += node =>
		{
			if (node is IChatListener chat)
				chat.Listen(chatSource);
		};

		// The layouts folder, with the autosave moved in from where it used to be.
		LayoutSlots.Prepare();
		// Before loading, in case the last session ended without doing it.
		LayoutCleanup.Run();

		foreach (OverlayWidget widget in LayoutLoader.Load())
		{
			AddChild(widget);
		}

		var editMode = new EditMode(channel, auth);

		// After the saved widgets, so dropped images join them.
		AddChild(new ImageDropHandler(editMode));
		AddChild(editMode);
		TopBar topBar = TopBarContent.Create(this, editMode, config, auth);
		// Anything but "bottom" means the top.
		topBar.AtBottom = config.TopBar.Edge == "bottom";
		AddChild(topBar);
		// A click that closes a menu must not also select a widget.
		editMode.IsBlocked = () => topBar.IsMenuOpen;
		topBar.KeepShown = () => editMode.IsOn && !editMode.IsPaused;
		editMode.FreeArea = () => topBar.FreeArea;
		// Pop-ups sit in the corner of what the top bar leaves free.
		AddChild(new ToastStack(() => topBar.FreeArea));

		// Viewers' words are only logged at Debug: username and length are enough otherwise.
		chatSource.MessageReceived += message =>
		{
			_log.Info("Message from {User}, {Length} characters", message.Username, message.Text.Length);
			_log.Debug("{User}: {Text}", message.Username, message.Text);
		};
		channel.Join();
	}

	// The end of the session: the window was closed or the game restarts.
	public override void _ExitTree()
	{
		LayoutCleanup.Run();
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
