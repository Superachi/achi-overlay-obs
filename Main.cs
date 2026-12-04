using Godot;
using System;

public partial class Main : Node
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		AppConfig config = ConfigLoader.Load();

		var chatSource = new AnonymousIrcChatSource();
		AddChild(chatSource);

		foreach (OverlayWidget widget in LayoutLoader.Load())
		{
			if (widget is ChatWidget chat)
			{
				chat.Listen(chatSource);
			}

			AddChild(widget);
		}

		// After the saved widgets, so dropped images join them.
		AddChild(new ImageDropHandler());

		// Temporary (top bar iteration 1): a test button.
		// A CanvasLayer draws above all widgets, whatever their layer.
		var uiLayer = new CanvasLayer();
		AddChild(uiLayer);
		var testButton = new ActionButton("Say hello", () => Log.Info("hello"));
		testButton.Position = new Vector2(40, 40);
		uiLayer.AddChild(testButton);

		chatSource.MessageReceived += message => Log.Info($"{message.Username}: {message.Text}");
		chatSource.JoinChannel(config.Twitch.Channel);
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
