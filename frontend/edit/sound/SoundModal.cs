using System.Linq;
using Godot;

// A modal for tweaking one sound of a widget. Changes are used at once, and all of a
// visit becomes one step in the history when it closes. Cancel puts everything back.
public static class SoundModal
{
	public static void Open(OverlayWidget widget, WidgetActions actions, string label,
		SoundSettings sound)
	{
		var opened = SoundSettings.Changeable.Select(property => sound.Get(property)).ToArray();

		var page = new ConfigPage(new ConfigTab(label, [new ConfigGroup(null, Rows(sound))]),
			_ => { })
		{ Visible = true };
		// A list that scrolls has no height of its own, and heights are only known
		// after layout.
		var rows = page.GetChild<Control>(0);
		rows.MinimumSizeChanged += () =>
			page.CustomMinimumSize = new Vector2(0, rows.GetCombinedMinimumSize().Y);

		Modal modal = null;
		var cancel = new ActionButton(new MenuEntry("Cancel", () =>
		{
			for (int i = 0; i < opened.Length; i++)
				sound.Set(SoundSettings.Changeable[i], opened[i]);

			modal.Close();
		}));
		var done = new ActionButton(new MenuEntry("Done", () => modal.Close()));

		modal = new Modal($"{WidgetTitle.Of(widget.Name)} - {label}", page, cancel, done);
		modal.Closing += () => Record(widget, actions, sound, opened);
		widget.GetTree().Root.AddChild(modal);
	}

	// Changed directly: the history only gets the result.
	private static WidgetProperty[] Rows(SoundSettings sound)
	{
		return [
			new SoundProperty("Sound", sound, file => sound.FileName = file),
			new ToggleProperty("Random volume", () => sound.RandomVolumeOn,
				on => sound.RandomVolumeOn = on, Reset: false),
			new NumberProperty("Volume", 0, 1, 0.01, () => sound.Volume,
				(value, _) => sound.Volume = (float)value,
				Reset: 1, Preview: value => sound.Volume = (float)value)
				{ Shown = () => !sound.RandomVolumeOn },
			new RangeProperty("Volume range", 0, 1, 0.01,
				() => sound.RandomVolume, (value, _) => sound.RandomVolume = value,
				value => sound.RandomVolume = value, Reset: Vector2.One)
				{ Shown = () => sound.RandomVolumeOn },
			new ToggleProperty("Random pitch", () => sound.RandomPitchOn,
				on => sound.RandomPitchOn = on, Reset: false),
			new NumberProperty("Pitch", SoundSettings.MinPitch, SoundSettings.MaxPitch, 0.01,
				() => sound.Pitch, (value, _) => sound.Pitch = (float)value,
				Reset: 1, Preview: value => sound.Pitch = (float)value)
				{ Shown = () => !sound.RandomPitchOn },
			new RangeProperty("Pitch range", SoundSettings.MinPitch, SoundSettings.MaxPitch, 0.01,
				() => sound.RandomPitch, (value, _) => sound.RandomPitch = value,
				value => sound.RandomPitch = value, Reset: Vector2.One)
				{ Shown = () => sound.RandomPitchOn },
			new NumberProperty("Max at once", 1, 16, 1, () => sound.MaxVoices,
				(value, _) => sound.MaxVoices = (int)value,
				Reset: 4, Preview: value => sound.MaxVoices = (int)value),
		];
	}

	private static void Record(OverlayWidget widget, WidgetActions actions, SoundSettings sound,
		Variant[] opened)
	{
		Change[] changes = SoundSettings.Changeable
			.Select((property, i) => new Change(property, opened[i], sound.Get(property)))
			.Where(change => !change.From.Obj.Equals(change.To.Obj))
			.ToArray();

		if (changes.Length > 0)
			actions.SetSettings(widget, sound, changes);
	}
}
