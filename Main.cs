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

		// Temporary (top bar iterations 1-3): a test button and dropdown.
		// A CanvasLayer draws above all widgets, whatever their layer.
		var uiLayer = new CanvasLayer();
		AddChild(uiLayer);
		var testButton = new ActionButton("Say hello", () => Log.Info("hello"));
		testButton.Position = new Vector2(40, 40);
		uiLayer.AddChild(testButton);

		var testDropdown = new Dropdown("View",
			new MenuEntry("Say hello", () => Log.Info("hello from the menu")),
			new MenuEntry("Say bye", () => Log.Info("bye from the menu")),
			new MenuEntry("More", Children: [
				new MenuEntry("Say hi", () => Log.Info("hi from a submenu")),
				new MenuEntry("Even more", Children: [
					new MenuEntry("Say hey", () => Log.Info("hey from two submenus deep")),
				]),
			]));
		testDropdown.Position = new Vector2(200, 40);
		uiLayer.AddChild(testDropdown);

		chatSource.MessageReceived += message => Log.Info($"{message.Username}: {message.Text}");
		chatSource.JoinChannel(config.Twitch.Channel);
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
