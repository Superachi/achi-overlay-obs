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
			new ConfigTab("Widget", [new ConfigGroup(null, Properties(actions))],
				"The box itself"),
		];
	}

	public override void Load(ConfigFile file)
	{
		base.Load(file);

		string section = Name;
		Words = file.GetValue(section, "words", Words).AsString();
		RemoveWinner = file.GetValue(section, "remove_winner", RemoveWinner).AsBool();
		Duration = file.GetValue(section, "duration", Duration).AsSingle();
		StartRate = file.GetValue(section, "start_rate", StartRate).AsSingle();
		Style.Load(file, section, "text");
	}

	public override void Save(ConfigFile file)
	{
		base.Save(file);

		string section = Name;
		file.SetValue(section, "words", Words);
		file.SetValue(section, "remove_winner", RemoveWinner);
		file.SetValue(section, "duration", Duration);
		file.SetValue(section, "start_rate", StartRate);
		Style.Save(file, section, "text");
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
				new ToggleProperty("Remove winner", () => RemoveWinner,
					on => actions.SetSetting(this, this, PropertyName.RemoveWinner, on), false)
				{
					Tooltip = "A word that won is left out of later spins, until all have won.",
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
				Number(actions, "Words a second at the start",
					"How fast the words pass when a spin begins.",
					PropertyName.StartRate, MinStartRate, MaxStartRate, 1, DefaultStartRate),
			]),
		], "The words and how they spin");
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
