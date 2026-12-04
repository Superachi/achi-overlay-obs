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

	private static Texture2D LoadIcon(string name)
	{
		return GD.Load<Texture2D>($"res://frontend/ui/icons/{name}.svg");
	}

	// What is in the top bar. The entries only log until their features exist.
	private TopBar CreateTopBar()
	{
		var view = new Dropdown(new MenuEntry("View", Tooltip: "View options", Icon: LoadIcon("eye"), Children: [
			new MenuEntry("Say hello", () => Log.Info("hello from the menu"),
				Tooltip: "Logs a hello", Icon: LoadIcon("eye")),
			new MenuEntry("More", Tooltip: "Further options",
				Icon: LoadIcon("pen-to-square"), Children: [
				new MenuEntry("Say hi", () => Log.Info("hi from a submenu"),
					Tooltip: "Logs a hi", Icon: LoadIcon("arrow-down")),
					new MenuEntry("Even more", Children: [
						new MenuEntry("Say hey", () => Log.Info("hey from two submenus deep")),
					]),
			]),
		]));
		var editMode = new ActionButton(new MenuEntry("Edit mode",
			() => Log.Info("edit mode clicked"), Tooltip: "Arrange the overlay",
			Icon: LoadIcon("pen-to-square")));

		var minimize = new ActionButton(new MenuEntry("",
			() => GetWindow().Mode = Window.ModeEnum.Minimized, Tooltip: "Minimize", Icon: LoadIcon("window-minimize")));
		var close = new ActionButton(new MenuEntry("",
			() => GetTree().Quit(), Tooltip: "Close the overlay", Icon: LoadIcon("xmark")));

		Control[] windowButtons = [minimize, close];
		if (WindowOrder.IsSupported)
		{
			var back = new ActionButton(new MenuEntry("",
				WindowOrder.SendToBack, Tooltip: "Send behind other windows",
				Icon: LoadIcon("arrow-down")));
			windowButtons = [back, .. windowButtons];
		}

		return new TopBar(left: [view, editMode], right: windowButtons);
	}
}
