// How the words of a word randomizer move: those passing in a spin, and the winner.
public partial class RandomizerWidget
{
	public Motion WordEnter { get; } = new("word_enter");
	public Motion WordExit { get; } = new("word_exit");
	public Motion WinnerEnter { get; } = new("winner_enter");
	// Played when the highlight's time is up.
	public Motion WinnerExit { get; } = new("winner_exit");

	// Whether moving words are cut off at the box's edges.
	public bool ClipWords { get; set; } = true;

	private ConfigTab MotionTab(WidgetActions actions)
	{
		ConfigGroup Group(string title, Motion motion, string side, string note = "") =>
			new(title, MotionRows.Create(this, actions, motion, side, withSound: false,
				durationNote: note));
		const string shortened = " Shortened while words pass faster than that.";

		return new ConfigTab("Motion", [
			new ConfigGroup(null, [
				TestSpinButton(),
				new ToggleProperty("Cut off at the box", () => ClipWords,
					on => actions.SetSetting(this, this, PropertyName.ClipWords, on), true)
				{
					Tooltip = "Hides passing words outside the widget's box, when a word motion is set. " +
						"The winner is never cut off.",
				},
			]),
			Group("Word enter", WordEnter, "Slide from", shortened),
			Group("Word leave", WordExit, "Slide to", shortened),
			Group("Winner enter", WinnerEnter, "Slide from"),
			Group("Winner leave (when Highlight ends is After a time)", WinnerExit, "Slide to"),
		], "How the words come and go");
	}

	private void LoadMotion(Godot.ConfigFile file, string section)
	{
		WordEnter.Load(file, section);
		WordExit.Load(file, section);
		WinnerEnter.Load(file, section);
		WinnerExit.Load(file, section);
		ClipWords = file.GetValue(section, "clip_words", ClipWords).AsBool();
	}

	private void SaveMotion(Godot.ConfigFile file, string section)
	{
		WordEnter.Save(file, section);
		WordExit.Save(file, section);
		WinnerEnter.Save(file, section);
		WinnerExit.Save(file, section);
		file.SetValue(section, "clip_words", ClipWords);
	}
}
