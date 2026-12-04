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

		AddChild(CreateTopBar());

		chatSource.MessageReceived += message => Log.Info($"{message.Username}: {message.Text}");
		chatSource.JoinChannel(config.Twitch.Channel);
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	// What is in the top bar. The entries only log until their features exist.
	private TopBar CreateTopBar()
	{
		var view = new Dropdown("View",
			new MenuEntry("Say hello", () => Log.Info("hello from the menu")),
			new MenuEntry("More", Children: [
				new MenuEntry("Say hi", () => Log.Info("hi from a submenu")),
			]));
		var editMode = new ActionButton("Edit mode", () => Log.Info("edit mode clicked"));

		var minimize = new ActionButton("_", () => GetWindow().Mode = Window.ModeEnum.Minimized);
		var close = new ActionButton("X", () => GetTree().Quit());

		Control[] windowButtons = [minimize, close];
		if (WindowOrder.IsSupported)
			windowButtons = [new ActionButton("↓", WindowOrder.SendToBack), .. windowButtons];

		return new TopBar(left: [view, editMode], right: windowButtons);
	}
}
