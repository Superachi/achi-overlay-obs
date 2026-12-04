using Godot;

// What is in the top bar. Some entries only log until their features exist.
public static class TopBarContent
{
	// Red on hover, for actions that take the overlay off the stream. See theme.tres.
	private const string Danger = "DangerButton";

	// The host is any node in the game, used to reach the window.
	public static TopBar Create(Node host, EditMode editMode)
	{
		var view = new Dropdown(new MenuEntry("View", Tooltip: "View options", Icon: Icons.Load("eye"), Children: [
			new MenuEntry("Say hello", () => Log.Info("hello from the menu"),
				Tooltip: "Logs a hello", Icon: Icons.Load("eye")),
			new MenuEntry("More", Tooltip: "Further options", Icon: Icons.Load("pen-to-square"), Children: [
				new MenuEntry("Say hi", () => Log.Info("hi from a submenu"),
					Tooltip: "Logs a hi", Icon: Icons.Load("arrow-down")),
				new MenuEntry("Even more", Children: [
					new MenuEntry("Say hey", () => Log.Info("hey from two submenus deep")),
				]),
			]),
		]));
		var edit = new ToggleButton(new MenuEntry("Edit mode", Tooltip: "Arrange the overlay",
			Icon: Icons.Load("pen-to-square")), editMode.Set);

		return new TopBar(left: [view, edit], right: CreateWindowButtons(host));
	}

	private static Control[] CreateWindowButtons(Node host)
	{
		var minimize = new ActionButton(new MenuEntry("", () => AskMinimize(host),
			Tooltip: "Minimize", Icon: Icons.Load("window-minimize")));
		var close = new ActionButton(new MenuEntry("", () => AskClose(host),
			Tooltip: "Close the overlay", Icon: Icons.Load("xmark"), Style: Danger));

		if (!WindowOrder.IsSupported)
			return [minimize, close];

		var back = new ActionButton(new MenuEntry("", WindowOrder.SendToBack,
			Tooltip: "Send behind other windows", Icon: Icons.Load("arrow-down")));
		if (!Rebuild.IsSupported)
			return [back, minimize, close];

		var restart = new ActionButton(new MenuEntry("", () => AskRestart(host),
			Tooltip: "Restart or rebuild", Icon: Icons.Load("rotate"), Style: Danger));
		return [restart, back, minimize, close];
	}

	private static void AskRestart(Node host)
	{
		Modal modal = null;
		var cancel = new ActionButton(new MenuEntry("Cancel", () => modal.Close()));
		var restart = new ActionButton(new MenuEntry("Restart", () => Go(false), Style: Danger));
		var rebuild = new ActionButton(new MenuEntry("Rebuild", () => Go(true), Style: Danger));

		modal = new Modal("Restart the overlay",
			"The overlay will disappear from your stream. " +
			"Rebuild is only needed after code or asset changes.",
			cancel, restart, rebuild);
		host.AddChild(modal);

		void Go(bool build)
		{
			modal.Close();
			Rebuild.Start(host, build);
		}
	}

	private static void AskMinimize(Node host)
	{
		host.AddChild(Modal.Confirm("Minimize the overlay",
			"OBS may show a frozen or empty picture while the overlay is minimized.",
			"Minimize", () => host.GetWindow().Mode = Window.ModeEnum.Minimized));
	}

	private static void AskClose(Node host)
	{
		host.AddChild(Modal.Confirm("Close the overlay",
			"The overlay will disappear from your stream.",
			"Close", () => host.GetTree().Quit(), Danger));
	}
}
