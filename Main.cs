using Godot;
using System;

public partial class Main : Node
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		// Before any UI is made.
		Palette.Apply(ThemeDB.GetProjectTheme());
		AddChild(new FocusGlow());
		AppConfig config = ConfigLoader.Load();

		var chatSource = new AnonymousIrcChatSource();
		AddChild(chatSource);
		var channel = new TwitchChannel(chatSource, config.Twitch.Channel);
		AddChild(channel);

		// The user's Twitch login, for reading their channel's events (issue #31).
		var auth = new TwitchAuth(new PlainFileTokenStore());
		AddChild(auth);
		// Listens for that channel's follows, subs, bits and raids while logged in.
		var events = new EventSubSource(auth);
		AddChild(events);
		AddChild(new StreamEventLogger(events));
		// For now only logs the channel's chat; the widgets still read IRC (iteration 7 swaps).
		var eventSubChat = new EventSubChatSource(auth, events);
		AddChild(eventSubChat);
		channel.Joined += eventSubChat.JoinChannel;

		// Before the widgets that play through it.
		AddChild(new Sounds());
		AddChild(new EmoteCache());

		// Tells drop zones what is being dragged over them.
		AddChild(new FileDrag());

		// Every chat widget listens, also one that is added later as a copy.
		ChildEnteredTree += node =>
		{
			if (node is ChatWidget chat)
				chat.Listen(chatSource);
		};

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
		topBar.KeepShown = () => editMode.IsOn;
		editMode.FreeArea = () => topBar.FreeArea;

		chatSource.MessageReceived += message => Log.Info($"{message.Username}: {message.Text}");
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
