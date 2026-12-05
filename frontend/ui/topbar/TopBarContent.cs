using System;
using Godot;

// What is in the top bar. Some entries only log until their features exist.
public static class TopBarContent
{
	// Red on hover, for actions that take the overlay off the stream. See theme.tres.
	private const string Danger = "DangerButton";

	// The host is any node in the game, used to reach the window.
	public static TopBar Create(Node host, EditMode editMode, AppConfig config)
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
		Dropdown add = CreateAddMenu(host, editMode);
		ToggleButton bounds = CreateBoundsToggle(editMode, config.Edit.ShowBounds);
		ToggleButton list = LayerListToggle.Create(editMode, config.LayerList);
		var edit = new ToggleButton(new MenuEntry("Edit mode", Tooltip: "Arrange the overlay",
			Icon: Icons.Load("pen-to-square")), on =>
			{
				editMode.Set(on);
				add.SetShown(on);
				bounds.SetShown(on);
				list.SetShown(on);
			});

		// The bar doesn't exist yet when the button that needs it is made.
		TopBar bar = null;
		ActionButton background = CreateBackgroundButton(host, editMode.Panels, config.Background,
			() => bar.FreeArea);

		// Deferred, so the whole bar is on screen when it is switched on.
		if (EditModeNote.Take())
			Callable.From(edit.SwitchOn).CallDeferred();

		bar = new TopBar(left: [view, edit, background, add, bounds, list],right: CreateWindowButtons(host, editMode));
		return bar;
	}

	// Opens the background's panel, or closes it.
	private static ActionButton CreateBackgroundButton(Node host, Control panels,
		BackgroundConfig settings, Func<Rect2> freeArea)
	{
		var background = new Background(settings);
		host.AddChild(background);
		BackgroundPanel panel = null;

		return new ActionButton(new MenuEntry("Background", () =>
		{
			if (GodotObject.IsInstanceValid(panel))
			{
				panel.Close();
				return;
			}

			panel = new BackgroundPanel(background, freeArea);
			panels.AddChild(panel);
		}, Tooltip: "What is behind the widgets"));
	}

	// Only shown in edit mode. Starts as it was left.
	private static ToggleButton CreateBoundsToggle(EditMode editMode, bool on)
	{
		bool saved = on;
		var bounds = new ToggleButton(new MenuEntry("Show bounds",
			Tooltip: "Outline every widget, also those with nothing to show"), show =>
			{
				editMode.ShowBounds = show;
				if (show == saved)
					return;

				saved = show;
				ConfigLoader.SaveShowBounds(show);
			});
		bounds.Visible = false;
		// Calls the action above, as a click would, which then saves nothing.
		if (on)
			bounds.SwitchOn();

		return bounds;
	}

	// Only shown in edit mode.
	private static Dropdown CreateAddMenu(Node host, EditMode editMode)
	{
		var add = new Dropdown(new MenuEntry("Add widget", Tooltip: "Put a new widget on the overlay",
			Children: [
				new MenuEntry("Chat", () => editMode.AddWidget("chat")),
				new MenuEntry("Clock", () => editMode.AddWidget("clock")),
				new MenuEntry("Log", () => editMode.AddWidget("log")),
				new MenuEntry("Image", () => ExplainImages(host)),
				new MenuEntry("Sound button", () => editMode.AddWidget("sound_button")),
				new MenuEntry("Game space", () => editMode.AddWidget("space")),
				// Widgets for trying out shared parts. More are added by the specs that need them.
				new MenuEntry("Test", Children: [
					new MenuEntry("Files test", () => editMode.AddWidget("test_files")),
					new MenuEntry("Letter animation test", () => editMode.AddWidget("test_letters")),
					new MenuEntry("Motion test", () => editMode.AddWidget("test_motion")),
					new MenuEntry("Sprite test", () => editMode.AddWidget("test_sprite")),
					new MenuEntry("Surface test", () => editMode.AddWidget("test_surface")),
					new MenuEntry("Text test", () => editMode.AddWidget("test_text")),
				]),
			]));
		add.Visible = false;
		return add;
	}

	// Images are added by dropping files, so we only say how.
	private static void ExplainImages(Node host)
	{
		Modal modal = null;
		var ok = new ActionButton(new MenuEntry("OK", () => modal.Close()));

		modal = new Modal("Add an image",
			"Drag PNG, JPG, GIF, ICO or SVG files from a folder onto the overlay " +
			"while edit mode is on.", ok);
		host.AddChild(modal);
	}

	private static Control[] CreateWindowButtons(Node host, EditMode editMode)
	{
		var minimize = new ActionButton(new MenuEntry("", () => AskMinimize(host),
			Tooltip: "Minimize", Icon: Icons.Load("window-minimize")));
		var close = new ActionButton(new MenuEntry("", () => AskClose(host),
			Tooltip: "Close the overlay", Icon: Icons.Load("xmark"), Style: Danger));

		var about = new ActionButton(new MenuEntry("About", () => AboutModal.Open(host),
			Tooltip: "About this app", Icon: Icons.Load("circle-info")));

		if (!WindowOrder.IsSupported)
			return [about, minimize, close];

		var back = new ActionButton(new MenuEntry("", WindowOrder.SendToBack,
			Tooltip: "Send behind other windows", Icon: Icons.Load("arrow-down")));
		if (!Rebuild.IsSupported)
			return [about, back, minimize, close];

		var restart = new ActionButton(new MenuEntry("Restart", () => AskRestart(host, editMode),
			Tooltip: Rebuild.IsExport ? "Restart the app" : "Restart or rebuild the app",
			Icon: Icons.Load("rotate"), Style: Danger));
		return [about, restart, back, minimize, close];
	}

	private static void AskRestart(Node host, EditMode editMode)
	{
		Modal modal = null;
		var cancel = new ActionButton(new MenuEntry("Cancel", () => modal.Close()));
		var restart = new ActionButton(new MenuEntry("Restart", () => Go(false), Style: Danger));
		var rebuild = new ActionButton(new MenuEntry("Rebuild", () => Go(true), Style: Danger));

		string message = "The overlay will disappear from your stream.";
		Control[] buttons = [cancel, restart];

		if (!Rebuild.IsExport)
		{
			message += " Rebuild is only needed after code or asset changes.\n\n" +
				LastBuild.Describe();
			buttons = [cancel, restart, rebuild];
		}

		modal = new Modal("Restart the overlay", message, buttons);
		host.AddChild(modal);

		void Go(bool build)
		{
			modal.Close();
			if (Rebuild.Start(host, build) && editMode.IsOn)
				EditModeNote.Leave();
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
