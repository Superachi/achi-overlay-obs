using Godot;
using System;

public partial class Main : Node
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		AppConfig config = ConfigLoader.Load();

		var chat = new ChatWidget
		{
			Name = "chat",
			Position = new Vector2(1511, 600),
			ZIndex = 10,
			MaxMessages = config.Overlay.MaxMessages
		};
		AddChild(chat);

		var chatSource = new AnonymousIrcChatSource();
		AddChild(chatSource);
		chat.Listen(chatSource);
		chatSource.MessageReceived += message => Log.Info($"{message.Username}: {message.Text}");
		chatSource.JoinChannel(config.Twitch.Channel);
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
