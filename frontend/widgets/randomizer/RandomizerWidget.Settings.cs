using System.Collections.Generic;
using System.Linq;
using Godot;

// The config menu of the word randomizer, and what it keeps in the layout file.
public partial class RandomizerWidget
{
	public override ConfigTab[] ConfigTabs(WidgetActions actions)
	{
		return [
			WordsTab(actions),
			new ConfigTab("Text", [new ConfigGroup(null, StyleRows(actions, Style))],
				"How the words look"),
			BoxTab(actions),
			WinnerTab(actions),
			MotionTab(actions),
			AudioTab(actions),
			new ConfigTab("Widget", [new ConfigGroup(null, Properties(actions))],
				"The box itself"),
		];
	}

	public override MenuEntry[] Menu(WidgetActions actions)
	{
		return [new MenuEntry("Test spin", Spin, Icon: Icons.Load("rotate")), .. base.Menu(actions)];
	}

	public override void Load(ConfigFile file)
	{
		base.Load(file);

		string section = Name;
		Words = file.GetValue(section, "words", Words).AsString();
		RemoveWinner = file.GetValue(section, "remove_winner", RemoveWinner).AsBool();
		Duration = file.GetValue(section, "duration", Duration).AsSingle();
		DurationVariation = file.GetValue(section, "duration_variation", DurationVariation)
			.AsSingle();
		StartRate = file.GetValue(section, "start_rate", StartRate).AsSingle();
		Style.Load(file, section, "text");
		ShowBox = file.GetValue(section, "box", ShowBox).AsBool();
		_boxStyle.Load(file, section, "box");
		LoadWinner(file, section);
		LoadAudio(file, section);
		LoadMotion(file, section);
	}

	public override void Save(ConfigFile file)
	{
		base.Save(file);

		string section = Name;
		file.SetValue(section, "words", Words);
		file.SetValue(section, "remove_winner", RemoveWinner);
		file.SetValue(section, "duration", Duration);
		file.SetValue(section, "duration_variation", DurationVariation);
		file.SetValue(section, "start_rate", StartRate);
		Style.Save(file, section, "text");
		file.SetValue(section, "box", ShowBox);
		_boxStyle.Save(file, section, "box");
		SaveWinner(file, section);
		SaveAudio(file, section);
		SaveMotion(file, section);
	}

	// A kind's own settings of the spin, on the Words tab.
	protected virtual WidgetProperty[] SpinRows(WidgetActions actions) => [];

	// The same as a click outside edit mode.
	private ButtonProperty TestSpinButton()
	{
		return new ButtonProperty("Test spin", Spin)
		{
			Tooltip = "Spins as a click does, also while in edit mode.",
		};
	}

	private ConfigTab WordsTab(WidgetActions actions)
	{
		return new ConfigTab("Words", [
			new ConfigGroup(null, [
				TestSpinButton(),
				new TextProperty("Words", () => Words,
					text => actions.SetSetting(this, this, PropertyName.Words, text), true)
				{
					Tooltip = "One word or phrase per line. Empty lines are skipped.",
				},
				new ToggleProperty("Remove winner", () => RemoveWinner,
					on => actions.SetSetting(this, this, PropertyName.RemoveWinner, on), false)
				{
					Tooltip = "A word that won is left out of later spins, until all have won. Switching " +
						"this off and on keeps them out; Put words back returns them.",
				},
				new ButtonProperty("Put words back", PutWordsBack)
				{
					Tooltip = "Lets every removed word win again.",
					Shown = () => RemoveWinner,
				},
			]),
			new ConfigGroup("Spin", [
				Number(actions, "Duration", "How many seconds a spin takes.",
					PropertyName.Duration, MinDuration, MaxDuration, 0.5, DefaultDuration),
				Number(actions, "Duration variation",
					"Makes each spin up to this many seconds longer or shorter, at random.",
					PropertyName.DurationVariation, 0, MaxDurationVariation, 0.1, 0),
				Number(actions, "Words a second at the start",
					"How fast the words pass when a spin begins.",
					PropertyName.StartRate, MinStartRate, MaxStartRate, 1, DefaultStartRate),
				.. SpinRows(actions),
			]),
		], "The words and how they spin");
	}

	private ConfigTab BoxTab(WidgetActions actions)
	{
		var show = new ToggleProperty("Box", () => ShowBox,
			on => actions.SetSetting(this, this, PropertyName.ShowBox, on), true)
		{
			Tooltip = "Draws a box behind the words. Switch off to use a graphic of your own.",
		};

		// The box's own settings, only while there is a box.
		WidgetProperty window = RectangleWindow.Create(this, actions, _boxStyle, "Box style",
			"Colour or texture, corners and mask of the box behind the words, in a window of its own.",
			DefaultBox()) with
		{
			Shown = () => ShowBox,
		};

		return new ConfigTab("Box", [new ConfigGroup(null, [show, window])],
			"The box behind the words");
	}

	private WidgetProperty[] StyleRows(WidgetActions actions, TextStyle style)
	{
		return TextStyleRows.Create(style, (property, value, scrolled) =>
			actions.SetSetting(this, style, property, value, scrolled));
	}

	// A number kept as a float property of this widget.
	private NumberProperty Number(WidgetActions actions, string label, string tooltip,
		StringName property, double min, double max, double step, float reset)
	{
		return new NumberProperty(label, min, max, step, () => Get(property).AsSingle(),
			(value, scrolled) => actions.SetSetting(this, this, property, (float)value, scrolled),
			Reset: reset, Preview: value => Set(property, (float)value))
		{
			Tooltip = tooltip,
		};
	}
}
