using Godot;

// How the winner of a word randomizer comes and goes, and the Motion tab.
public partial class RandomizerWidget
{
	public Motion WinnerEnter { get; } = new("winner_enter");
	// Played when the highlight's time is up.
	public Motion WinnerExit { get; } = new("winner_exit");

	// A kind's own groups of the Motion tab, around those of the winner.
	protected virtual ConfigGroup[] WordMotionGroups(WidgetActions actions) => [];

	protected ConfigGroup MotionGroup(WidgetActions actions, string title, Motion motion,
		string side, string note = "")
	{
		return new ConfigGroup(title, MotionRows.Create(this, actions, motion, side,
			withSound: false, durationNote: note));
	}

	private ConfigTab MotionTab(WidgetActions actions)
	{
		return new ConfigTab("Motion", [
			new ConfigGroup(null, [TestSpinButton(), .. MotionToggles(actions)]),
			.. WordMotionGroups(actions),
			MotionGroup(actions, "Winner enter", WinnerEnter, "Slide from"),
			MotionGroup(actions, "Winner leave (when Highlight ends is After a time)", WinnerExit,
				"Slide to"),
		], "How the words come and go");
	}

	// A kind's own switches, at the top of the Motion tab.
	protected virtual WidgetProperty[] MotionToggles(WidgetActions actions) => [];

	private void LoadMotion(ConfigFile file, string section)
	{
		WinnerEnter.Load(file, section);
		WinnerExit.Load(file, section);
	}

	private void SaveMotion(ConfigFile file, string section)
	{
		WinnerEnter.Save(file, section);
		WinnerExit.Save(file, section);
	}
}
