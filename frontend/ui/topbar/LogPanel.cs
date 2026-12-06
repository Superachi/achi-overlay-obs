using System;
using System.Linq;
using Godot;

// Debug > Logging: which levels and categories are logged, in a floating panel like the
// Background's. The switches are kept in config.cfg by LogSettings, not in the edit history.
public partial class LogPanel : FloatingPanel
{
	private static readonly Vector2 SmallestSize = new(340, 160);

	// The Data category is never switched off, so these changes are always on record.
	private static readonly Logger _log = Log.For(LogFilter.DataCategory);

	private readonly ConfigPage _page;

	// Godot needs a constructor without parameters.
	public LogPanel() { }

	public LogPanel(Func<Rect2> freeArea) : base("Logging", () => true, freeArea)
	{
		ThemeTypeVariation = "FrostedPanel";
		CustomMinimumSize = SmallestSize;
		Rows.AddChild(new HSeparator());

		var tab = new ConfigTab("Logging", [
			new ConfigGroup("Level", [LevelProperty()]),
			new ConfigGroup("Categories", CategoryProperties()),
			new ConfigGroup(null, [TestProperty()]),
		]);
		_page = new ConfigPage(tab, _ => { }) { Visible = true };
		Rows.AddChild(_page);
		Rows.AddChild(new Control { CustomMinimumSize = new Vector2(0, Padding / 2) });
	}

	public override void _Ready()
	{
		base._Ready();
		Frost.Apply(this);
	}

	// Builds the settings first, which pop in along with us.
	protected override async void Open()
	{
		if (!await Prepare(SmallestSize, _page))
			return;

		base.Open();
		PopInSequence.Play(_page);
	}

	public override void _Process(double delta)
	{
		FitHeight(_page, SmallestSize);
		base._Process(delta);
	}

	// Top left of the free area, below the top bar.
	protected override void Place()
	{
		Position = FreeArea().Position + new Vector2(Padding, Padding);
	}

	private static WidgetProperty LevelProperty()
	{
		return new ChoiceProperty("Lowest level", ["Debug", "Info"],
			() => LogFilter.MinLevel <= LogLevel.Debug ? 0 : 1,
			choice => SetLevel(choice == 0 ? LogLevel.Debug : LogLevel.Info), Reset: 1)
		{
			Tooltip = "Debug adds detail for finding bugs. Warnings and errors always show.",
		};
	}

	// The Data category is left out: it is always on.
	private static WidgetProperty[] CategoryProperties()
	{
		return Log.Categories.Where(name => name != LogFilter.DataCategory)
			.Select(name => (WidgetProperty)new ToggleProperty(name,
				() => LogFilter.IsEnabled(name), on => SetEnabled(name, on), Reset: true)
			{
				Tooltip = $"Whether the {name} category logs its Debug and Info lines. " +
					"Its warnings and errors always show.",
			}).ToArray();
	}

	// Switching off is logged first, so it is the last line of that category.
	private static void SetEnabled(string category, bool on)
	{
		// The panel also sets what is already so, such as when a row is reset.
		if (LogFilter.IsEnabled(category) == on)
			return;

		if (!on)
			_log.Info("Category {Name} switched off", category);

		LogFilter.SetEnabled(category, on);

		if (on)
			_log.Info("Category {Name} switched on", category);
	}

	private static void SetLevel(LogLevel level)
	{
		if (LogFilter.MinLevel == level)
			return;

		LogFilter.SetMinLevel(level);
		_log.Info("Lowest level set to {Level}", level);
	}

	private static WidgetProperty TestProperty()
	{
		return new ButtonProperty("Write test lines", WriteTestLines)
		{
			Tooltip = "Logs a few lines of every level, to try the switches.",
		};
	}

	// One line of each kind, three of them in one scope.
	private static void WriteTestLines()
	{
		Logger test = Log.For("Test");

		using (Log.Scope("Operation", Guid.NewGuid().ToString("N")[..4]))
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
