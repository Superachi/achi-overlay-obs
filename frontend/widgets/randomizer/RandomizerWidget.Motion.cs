// How the words of a word randomizer move: those passing in a spin, and the winner.
public partial class RandomizerWidget
{
	public Motion WordEnter { get; } = new("word_enter");
	public Motion WordExit { get; } = new("word_exit");
	public Motion WinnerEnter { get; } = new("winner_enter");

	// Whether moving words are cut off at the box's edges.
	public bool ClipWords { get; set; } = true;

	private ConfigTab MotionTab(WidgetActions actions)
	{
		ConfigGroup Group(string title, Motion motion, string side) =>
			new(title, MotionRows.Create(this, actions, motion, side, withSound: false));

		return new ConfigTab("Motion", [
			new ConfigGroup(null, [
				TestSpinButton(),
				new ToggleProperty("Cut off at the box", () => ClipWords,
					on => actions.SetSetting(this, this, PropertyName.ClipWords, on), true)
				{
					Tooltip = "Hides what moves outside the widget's box. The winner is only cut off " +
						"while it comes in.",
				},
			]),
			Group("Word enter", WordEnter, "Slide from"),
			Group("Word leave", WordExit, "Slide to"),
			Group("Winner enter", WinnerEnter, "Slide from"),
		], "How the words come and go");
	}

	private void LoadMotion(Godot.ConfigFile file, string section)
	{
		WordEnter.Load(file, section);
		WordExit.Load(file, section);
		WinnerEnter.Load(file, section);
		ClipWords = file.GetValue(section, "clip_words", ClipWords).AsBool();
	}

	private void SaveMotion(Godot.ConfigFile file, string section)
	{
		WordEnter.Save(file, section);
		WordExit.Save(file, section);
		WinnerEnter.Save(file, section);
		file.SetValue(section, "clip_words", ClipWords);
	}
}
