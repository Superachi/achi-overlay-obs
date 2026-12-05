using System;
using Godot;

// The settings of one sound, in a widget's menu and in the sound window. set is told
// how to make a change that counts: a property, its value, and whether it is part
// of a run of scrolling. Sliders preview by changing the sound directly.
public static class SoundRows
{
	// Without configure, the sound's row has no button for it.
	public static WidgetProperty[] Create(SoundSettings sound,
		Action<StringName, Variant, bool> set, LinkedWindow configure = null)
	{
		return [
			new SoundProperty("Sound", sound,
				file => set(SoundSettings.PropertyName.FileName, file, false), configure)
			{
				Tooltip = "The sound file (WAV or MP3). Drop it here or browse for it.",
			},
			new NumberProperty("Volume", 0, 1, 0.01, () => sound.Volume,
				(value, scrolled) => set(SoundSettings.PropertyName.Volume, value, scrolled),
				Reset: 1, Preview: value => sound.Volume = (float)value)
			{
				Tooltip = "How loud it plays.",
			},
			new NumberProperty("Volume variation", 0, 1, 0.01, () => sound.VolumeVariation,
				(value, scrolled) => set(SoundSettings.PropertyName.VolumeVariation, value, scrolled),
				Reset: 0, Preview: value => sound.VolumeVariation = (float)value)
			{
				Tooltip = "Makes each play a bit louder or softer at random.",
			},
			new NumberProperty("Pitch", SoundSettings.MinPitch, SoundSettings.MaxPitch, 0.01,
				() => sound.Pitch,
				(value, scrolled) => set(SoundSettings.PropertyName.Pitch, value, scrolled),
				Reset: 1, Preview: value => sound.Pitch = (float)value)
			{
				Tooltip = "Higher or lower sounding. Higher also plays faster.",
			},
			new NumberProperty("Pitch variation", 0, 1, 0.01, () => sound.PitchVariation,
				(value, scrolled) => set(SoundSettings.PropertyName.PitchVariation, value, scrolled),
				Reset: 0, Preview: value => sound.PitchVariation = (float)value)
			{
				Tooltip = "Changes the pitch a little at random each time, so repeats sound less alike.",
			},
			new NumberProperty("Max at once", 1, SoundSettings.MostVoices, 1, () => sound.MaxVoices,
				(value, scrolled) => set(SoundSettings.PropertyName.MaxVoices, (int)value, scrolled),
				Reset: 4, Preview: value => sound.MaxVoices = (int)value)
			{
				Tooltip = "How many copies can play over each other. The oldest is cut off after that.",
			},
		];
	}
}
