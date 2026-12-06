using Godot;

// The window of Debug > Logging: which categories and levels are logged.
// The switches are kept in config.cfg by LogSettings.
public static class LogMenu
{
	public static void Open(Node host)
	{
		Modal modal = null;
		var test = new ActionButton(new MenuEntry("Write test lines", WriteTestLines,
			Tooltip: "Log a few lines of every level, to try the switches"));
		var close = new ActionButton(new MenuEntry("Close", () => modal.Close()));

		modal = new Modal("Logging", CreateContent(), test, close);
		host.AddChild(modal);
	}

	private static Control CreateContent()
	{
		var rows = new VBoxContainer();
		rows.AddThemeConstantOverride("separation", 4);

		rows.AddChild(new Label { Text = "Lowest level shown. Warnings and errors always show." });
		var group = new ButtonGroup();
		foreach (LogLevel level in new[] { LogLevel.Debug, LogLevel.Info })
		{
			var radio = new ToggleButton(new MenuEntry(level.ToString()), on =>
			{
				if (on)
					LogFilter.SetMinLevel(level);
			}, dotLeft: true) { Group = group };
			radio.ShowState(LogFilter.MinLevel == level);
			rows.AddChild(radio);
		}

		rows.AddChild(new Label { Text = "\nCategories (the Data category is always on)" });
		foreach (string category in Log.Categories)
		{
			if (category == LogFilter.DataCategory)
				continue;

			string name = category;
			var toggle = new ToggleButton(new MenuEntry(name),
				on => LogFilter.SetEnabled(name, on), dotLeft: true);
			toggle.ShowState(LogFilter.IsEnabled(name));
			rows.AddChild(toggle);
		}

		return rows;
	}

	// One line of each kind, three of them in one scope.
	private static void WriteTestLines()
	{
		Logger test = Log.For("Test");

		using (Log.Scope("Operation", System.Guid.NewGuid().ToString("N")[..4]))
		{
			test.Info("Saved slot {Slot} with {Count} widgets", "Intro", 12);
			test.Debug("Read {Sections} sections", 5);
			test.Info("Token is {Token}", Log.Secret("hunter2"));
		}

		test.Info("Outside the scope");
		test.Warning("A test warning");
		test.Error("A test error");
		Log.For(LogFilter.DataCategory).Info("Test change to {Slot}", "Intro");
	}
}
