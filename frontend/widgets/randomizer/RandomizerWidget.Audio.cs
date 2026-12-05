using System;
using Godot;

// The sounds of a word randomizer: a tick as words pass and one for the result.
public partial class RandomizerWidget
{
	public const int MaxTickEvery = 20;

	private int _tickEvery = 1;

	public SoundSettings Tick { get; } = new("tick_sound");
	public SoundSettings Result { get; } = new("result_sound");

	// A tick for the first word of a spin, and each this many on.
	public int TickEvery
	{
		get => _tickEvery;
		set => _tickEvery = Math.Clamp(value, 1, MaxTickEvery);
	}

	// Whether the word that reveals the winner goes without a tick.
	public bool SkipLastTick { get; set; }

	// A word came by; its number in the spin, from 0.
	private void PlayTick(int word, bool reveal)
	{
		if (reveal && SkipLastTick)
			return;

		// A hidden or deleted widget is silent.
		if (IsDrawn && Every.Reached(word, word + 1, TickEvery))
			Sounds.Play(Tick);
	}

	private void PlayResult()
	{
		if (IsDrawn)
			Sounds.Play(Result);
	}

	private ConfigTab AudioTab(WidgetActions actions)
	{
		return new ConfigTab("Audio", [
			new ConfigGroup(null, [TestSpinButton()]),
			new ConfigGroup("Tick", [
				SoundRow.Create(this, actions, "Tick sound",
					"A sound played as words pass during a spin.", Tick),
				new NumberProperty("Tick sound every X words", 1, MaxTickEvery, 1, () => TickEvery,
					(value, scrolled) => actions.SetSetting(this, this, PropertyName.TickEvery,
						(int)value, scrolled),
					Reset: 1, Preview: value => TickEvery = (int)value)
				{
					Tooltip = "1 plays it for every word, 3 for every third.",
				},
				new ToggleProperty("No tick on the winner", () => SkipLastTick,
					on => actions.SetSetting(this, this, PropertyName.SkipLastTick, on), false)
				{
					Tooltip = "Leaves out the tick of the last word, the one that reveals the winner.",
				},
			]),
			new ConfigGroup("Result", [
				SoundRow.Create(this, actions, "Result sound",
					"A sound played once when the spin settles.", Result),
			]),
		], "The sounds of a spin");
	}

	private void LoadAudio(ConfigFile file, string section)
	{
		Tick.Load(file, section);
		Result.Load(file, section);
		TickEvery = file.GetValue(section, "tick_every", TickEvery).AsInt32();
		SkipLastTick = file.GetValue(section, "skip_last_tick", SkipLastTick).AsBool();
	}

	private void SaveAudio(ConfigFile file, string section)
	{
		Tick.Save(file, section);
		Result.Save(file, section);
		file.SetValue(section, "tick_every", TickEvery);
		file.SetValue(section, "skip_last_tick", SkipLastTick);
	}
}
