using Godot;

// What is in the top bar. The entries only log until their features exist.
public static class TopBarContent
{
	// The host is any node in the game, used to reach the window.
	public static TopBar Create(Node host)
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
			new MenuEntry("Show modal", () => ShowTestModal(host)),
		]));
		var editMode = new ActionButton(new MenuEntry("Edit mode",
			() => Log.Info("edit mode clicked"), Tooltip: "Arrange the overlay",
			Icon: Icons.Load("pen-to-square")));

		return new TopBar(left: [view, editMode], right: CreateWindowButtons(host));
	}

	// Temporary: tries out the modal and its bottom row.
	private static void ShowTestModal(Node host)
	{
		Modal modal = null;
		var options = new Dropdown(new MenuEntry("Options", Children: [
			new MenuEntry("First", () => Log.Info("first option")),
			new MenuEntry("Second", () => Log.Info("second option")),
		]));
		var ok = new ActionButton(new MenuEntry("OK", () => modal.Close()));

		modal = new Modal("Test modal",
			"This is a test message, long enough that it has to wrap onto a second line.",
			options, ok);
		host.AddChild(modal);
	}

	private static Control[] CreateWindowButtons(Node host)
	{
		var minimize = new ActionButton(new MenuEntry("",
			() => host.GetWindow().Mode = Window.ModeEnum.Minimized,
			Tooltip: "Minimize", Icon: Icons.Load("window-minimize")));
		var close = new ActionButton(new MenuEntry("",
			() => host.GetTree().Quit(), Tooltip: "Close the overlay", Icon: Icons.Load("xmark")));

		if (!WindowOrder.IsSupported)
			return [minimize, close];

		var back = new ActionButton(new MenuEntry("", WindowOrder.SendToBack,
			Tooltip: "Send behind other windows", Icon: Icons.Load("arrow-down")));
		return [back, minimize, close];
	}
}
