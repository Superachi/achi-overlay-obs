using Godot;

// The config menu of the word rotator, and what it keeps in the layout file.
public partial class RotatorWidget
{
	public override ConfigTab[] ConfigTabs(WidgetActions actions)
	{
		return [
			WordsTab(actions),
			new ConfigTab("Text", [new ConfigGroup(null, TextStyleRows.Create(Style,
				(property, value, scrolled) => actions.SetSetting(this, Style, property, value,
					scrolled)))], "How the words look"),
			BoxTab(actions),
			new ConfigTab("Audio", [new ConfigGroup(null, [
				SoundRow.Create(this, actions, "Tick sound",
					"A sound played as the list moves on a word, by itself or by a click.", Tick),
			])], "The sound of a step"),
			new ConfigTab("Widget", [new ConfigGroup(null, Properties(actions))], "The box itself"),
		];
	}

	public override MenuEntry[] Menu(WidgetActions actions)
	{
		return [
			new MenuEntry("Step forward", () => Step(1)),
			new MenuEntry("Step back", () => Step(-1)),
			MenuEntry.Separator,
			.. base.Menu(actions),
		];
	}

	public override void Load(ConfigFile file)
	{
		base.Load(file);

		string section = Name;
		Words = file.GetValue(section, "words", Words).AsString();
		WordsShown = file.GetValue(section, "rot_shown", WordsShown).AsInt32();
		Direction = file.GetValue(section, "rot_direction", Direction).AsInt32();
		Pause = file.GetValue(section, "rot_pause", Pause).AsSingle();
		SlideTime = file.GetValue(section, "rot_slide", SlideTime).AsSingle();
		Rotating = file.GetValue(section, "rot_rotating", Rotating).AsBool();
		ClickToStep = file.GetValue(section, "rot_click", ClickToStep).AsBool();
		Style.Load(file, section, "text");
		ShowBox = file.GetValue(section, "box", ShowBox).AsBool();
		_boxStyle.Load(file, section, "box");
		Tick.Load(file, section);
	}

	public override void Save(ConfigFile file)
	{
		base.Save(file);

		string section = Name;
		file.SetValue(section, "words", Words);
		file.SetValue(section, "rot_shown", WordsShown);
		file.SetValue(section, "rot_direction", Direction);
		file.SetValue(section, "rot_pause", Pause);
		file.SetValue(section, "rot_slide", SlideTime);
		file.SetValue(section, "rot_rotating", Rotating);
		file.SetValue(section, "rot_click", ClickToStep);
		Style.Save(file, section, "text");
		file.SetValue(section, "box", ShowBox);
		_boxStyle.Save(file, section, "box");
		Tick.Save(file, section);
	}

	private ConfigTab WordsTab(WidgetActions actions)
	{
		return new ConfigTab("Words", [
			new ConfigGroup(null, [
				new TextProperty("Words", () => Words,
					text => actions.SetSetting(this, this, PropertyName.Words, text), true)
				{
					Tooltip = "One word or phrase per line. Empty lines are skipped.",
				},
			]),
			new ConfigGroup("Rotation", [
				new ToggleProperty("Rotating", () => Rotating,
					on => actions.SetSetting(this, this, PropertyName.Rotating, on), true)
				{
					Tooltip = "Moves the list on by itself. Off holds it still; clicks still work.",
				},
				new ToggleProperty("Click to step", () => ClickToStep,
					on => actions.SetSetting(this, this, PropertyName.ClickToStep, on), true)
				{
					Tooltip = "Click goes one word on, right-click one word back. Only outside edit mode.",
				},
				new NumberProperty("Words shown", WordStrip.MinShown, WordStrip.MaxShown, 1,
					() => WordsShown,
					(value, scrolled) => actions.SetSetting(this, this, PropertyName.WordsShown,
						(int)value, scrolled),
					Reset: 5, Preview: value => WordsShown = (int)value)
				{
					Tooltip = "How many words are in view at once. A list that fits stands still.",
				},
				new ChoiceProperty("Direction", ["Up", "Down", "Left", "Right"], () => Direction,
					choice => actions.SetSetting(this, this, PropertyName.Direction, choice),
					Reset: WordStrip.Up)
				{
					Tooltip = "Which way the words move. For Left and Right, a wide box keeps them apart.",
				},
				Number(actions, "Pause", "Seconds a position stays before the list moves on.",
					PropertyName.Pause, MinPause, MaxPause, 0.5, DefaultPause),
				Number(actions, "Slide time", "Seconds one step takes.", PropertyName.SlideTime,
					MinSlide, MaxSlide, 0.1, DefaultSlide),
				new ButtonProperty("Step now", () => Step(1))
				{
					Tooltip = "Moves the list on one word, also while in edit mode.",
				},
				new ButtonProperty("Step back", () => Step(-1))
				{
					Tooltip = "Moves the list back one word, also while in edit mode.",
				},
			]),
		], "The words and how they rotate");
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
