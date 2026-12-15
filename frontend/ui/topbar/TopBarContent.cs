using System;
using Godot;

// What is in the top bar.
public static class TopBarContent
{
	private static readonly Logger _log = Log.For("Window");

	// Red on hover, for actions that take the overlay off the stream. See theme.tres.
	private const string Danger = "DangerButton";

	// The host is any node in the game, used to reach the window.
	public static TopBar Create(Node host, EditMode editMode, AppConfig config, TwitchAuth auth)
	{
		// The bar doesn't exist yet when the buttons that need it are made.
		TopBar bar = null;
		Dropdown debug = CreateDebugMenu(editMode.Panels, () => bar.FreeArea);
		ToggleButton list = LayerListToggle.Create(editMode, config);
		ToggleButton edit = null;
		EditPause pause = null;
		ActionButton background = CreateBackgroundButton(host, editMode.Panels, config.Background,
			() => bar.FreeArea, clearing => pause.OnClearingChanged(clearing));

		ActionButton microphone = CreateMicrophoneButton(editMode.Panels, () => bar.FreeArea);

		// Only in edit mode: a layout switch would show on the stream.
		ActionButton layouts = CreateLayoutsButton(host, editMode, () => bar.FreeArea);
		layouts.Visible = false;

		edit = new ToggleButton(new MenuEntry("Edit mode", Tooltip: "Arrange the overlay",
			Icon: Icons.Load("pen-to-square")), on =>
			{
				// Clicked while paused, where it shows as off: we carry on as before.
				if (on && editMode.IsPaused)
				{
					pause.Set(false);
					return;
				}

				editMode.Set(on);
				list.SetShown(on);
				layouts.SetShown(on);
			});

		pause = new EditPause(editMode, edit, list, layouts);
		host.AddChild(pause);

		// Deferred, so the whole bar is on screen when it is switched on.
		if (EditModeNote.Take())
			Callable.From(edit.SwitchOn).CallDeferred();

		// Twitch is on the right, where nothing appears or disappears next to it.
		Control[] right = [
			TwitchButton.Create(host, auth),
			BellButton.Create(editMode.Panels, () => bar.FreeArea),
			.. CreateWindowButtons(host, editMode),
		];
		bar = new TopBar(left: [debug, background, microphone, edit, list, layouts], right: right);
		return bar;
	}

	// Tools for developing the overlay. More are added as entries here.
	private static Dropdown CreateDebugMenu(Control panels, Func<Rect2> freeArea)
	{
		return new Dropdown(new MenuEntry("Debug", Tooltip: "Developer tools",
			Icon: Icons.Load("bug"), Children: [
				new MenuEntry("Open game files", OpenGameFiles,
					Tooltip: "Show the folder with the saved layout, settings and files",
					Icon: Icons.Load("file")),
				new MenuEntry("Logging", () => ToggleLogPanel(panels, freeArea),
					Tooltip: "Choose which categories and levels are logged",
					Icon: Icons.Load("wrench")),
				TestNotifications(),
			]));
	}

	// Debug > Test notification: one of each level, and a few at once to see them stack.
	private static MenuEntry TestNotifications()
	{
		return new MenuEntry("Test notification", Tooltip: "Show a notification",
			Icon: Icons.Load("bell"), Children: [
				new MenuEntry("Info", () => Notifications.Info("Test info", "Something to know.")),
				new MenuEntry("Warning", () => Notifications.Warning("Test warning", "Something to check.")),
				new MenuEntry("Error", () => Notifications.Error("Test error", "Something went wrong.")),
				new MenuEntry("With a button", () => Notifications.Warning("Test button",
					"This one has a button.",
					new NotificationAction("Do it", () => Notifications.Info("Test button", "Done.")))),
				new MenuEntry("Several at once", TestSeveral,
					Tooltip: "Four different ones, then the same one twice"),
			]);
	}

	private static void TestSeveral()
	{
		for (int number = 1; number <= 4; number++)
			Notifications.Info($"Test {number}", $"Message number {number}.");

		Notifications.Warning("Test repeat", "The same again.");
		Notifications.Warning("Test repeat", "The same again.");
	}

	private static LogPanel _logPanel;

	// Opens the logging panel, or closes it.
	private static void ToggleLogPanel(Control panels, Func<Rect2> freeArea)
	{
		if (GodotObject.IsInstanceValid(_logPanel) && !_logPanel.IsClosing)
		{
			_logPanel.Close();
			return;
		}

		_logPanel = new LogPanel(freeArea);
		panels.AddChild(_logPanel);
	}

	// The user:// folder, in the system's file manager.
	private static void OpenGameFiles()
	{
		string folder = ProjectSettings.GlobalizePath("user://");
		Error error = OS.ShellShowInFileManager(folder);
		if (error != Error.Ok)
			_log.Error("Could not open the game files folder: {Error}", error);
	}

	// Opens the background's panel, or closes it.
	private static ActionButton CreateBackgroundButton(Node host, Control panels,
		BackgroundConfig settings, Func<Rect2> freeArea, Action<bool> onClearing)
	{
		var background = new Background(settings);
		background.ClearingChanged += onClearing;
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

	// Opens the microphone's panel, or closes it.
	private static ActionButton CreateMicrophoneButton(Control panels, Func<Rect2> freeArea)
	{
		MicrophonePanel panel = null;

		return new ActionButton(new MenuEntry("Microphone", () =>
		{
			if (GodotObject.IsInstanceValid(panel) && !panel.IsClosing)
			{
				panel.Close();
				return;
			}

			panel = new MicrophonePanel(freeArea);
			panels.AddChild(panel);
		}, Tooltip: "Pick the microphone the overlay listens to. " +
			"The list shows your device names, so keep it closed on stream."));
	}

	// Opens the layouts panel, or closes it.
	private static ActionButton CreateLayoutsButton(Node host, EditMode editMode, Func<Rect2> freeArea)
	{
		LayoutsPanel panel = null;

		return new ActionButton(new MenuEntry("Layouts", () =>
		{
			if (GodotObject.IsInstanceValid(panel) && !panel.IsClosing)
			{
				panel.Close();
				return;
			}

			panel = new LayoutsPanel(host, editMode, freeArea);
			editMode.Panels.AddChild(panel);
		}, Tooltip: "Save, load, rename and delete layouts"));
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
