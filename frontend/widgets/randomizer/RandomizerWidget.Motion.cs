// How the words of a word randomizer move: those passing in a spin, and the winner.
public partial class RandomizerWidget
{
	public Motion WordEnter { get; } = new("word_enter");
	public Motion WordExit { get; } = new("word_exit");
	public Motion WinnerEnter { get; } = new("winner_enter");

	// Whether the word before the winner goes without the leave motion.
	public bool SkipLastExit { get; set; }

	// Whether moving words are cut off at the box's edges.
	public bool ClipWords { get; set; } = true;

	private ConfigTab MotionTab(WidgetActions actions)
	{
		ConfigGroup Group(string title, Motion motion, string side, string note = "") =>
			new(title, MotionRows.Create(this, actions, motion, side, withSound: false,
				durationNote: note));
		const string shortened = " Shortened while words pass faster than that. At constant speed, a passing " +
			"word takes as long as it stays instead.";

		var skipLast = new ToggleProperty("No motion for the last word", () => SkipLastExit,
			on => actions.SetSetting(this, this, PropertyName.SkipLastExit, on), false)
		{
			Tooltip = "The word before the winner goes at once, without the leave motion.",
		};
		ConfigGroup leave = Group("Word leave", WordExit, "Slide to", shortened);

		return new ConfigTab("Motion", [
			new ConfigGroup(null, [
				TestSpinButton(),
				new ToggleProperty("Cut off at the box", () => ClipWords,
					on => actions.SetSetting(this, this, PropertyName.ClipWords, on), true)
				{
					Tooltip = "Hides what moves outside the widget's box, when a motion is set. The " +
						"winner is only cut off while it comes in.",
				},
			]),
			Group("Word enter", WordEnter, "Slide from", shortened),
			leave with { Properties = [skipLast, .. leave.Properties] },
			Group("Winner enter", WinnerEnter, "Slide from"),
		], "How the words come and go");
	}

	private void LoadMotion(Godot.ConfigFile file, string section)
	{
		WordEnter.Load(file, section);
		WordExit.Load(file, section);
		WinnerEnter.Load(file, section);
		ClipWords = file.GetValue(section, "clip_words", ClipWords).AsBool();
		SkipLastExit = file.GetValue(section, "skip_last_exit", SkipLastExit).AsBool();
	}

	private void SaveMotion(Godot.ConfigFile file, string section)
	{
		WordEnter.Save(file, section);
		WordExit.Save(file, section);
		WinnerEnter.Save(file, section);
		file.SetValue(section, "clip_words", ClipWords);
		file.SetValue(section, "skip_last_exit", SkipLastExit);
	}
}
