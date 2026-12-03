using Godot;
using System;

public partial class Main : Node
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		AppConfig config = ConfigLoader.Load();

		var overlay = new ChatOverlay
		{
			Position = new Vector2(42, 35),
			MaxMessages = config.Overlay.MaxMessages
		};
		AddChild(overlay);

		var chatSource = new AnonymousIrcChatSource();
		AddChild(chatSource);
		overlay.Listen(chatSource);
		chatSource.MessageReceived += message => Log.Info($"{message.Username}: {message.Text}");
		chatSource.JoinChannel(config.Twitch.Channel);
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
