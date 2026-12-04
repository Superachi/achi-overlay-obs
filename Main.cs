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
		var view = new Dropdown(new MenuEntry("View", Tooltip: "View options", Children: [
			new MenuEntry("Say hello", () => Log.Info("hello from the menu"),
				Tooltip: "Logs a hello"),
			new MenuEntry("More", Tooltip: "Further options", Children: [
				new MenuEntry("Say hi", () => Log.Info("hi from a submenu"),
					Tooltip: "Logs a hi"),
			]),
		]));
		var editMode = new ActionButton(new MenuEntry("Edit mode",
			() => Log.Info("edit mode clicked"), Tooltip: "Arrange the overlay"));

		var minimize = new ActionButton(new MenuEntry("_",
			() => GetWindow().Mode = Window.ModeEnum.Minimized, Tooltip: "Minimize"));
		var close = new ActionButton(new MenuEntry("X",
			() => GetTree().Quit(), Tooltip: "Close the overlay"));

		Control[] windowButtons = [minimize, close];
		if (WindowOrder.IsSupported)
		{
			var back = new ActionButton(new MenuEntry("↓",
				WindowOrder.SendToBack, Tooltip: "Send behind other windows"));
			windowButtons = [back, .. windowButtons];
		}

		return new TopBar(left: [view, editMode], right: windowButtons);
	}
}
