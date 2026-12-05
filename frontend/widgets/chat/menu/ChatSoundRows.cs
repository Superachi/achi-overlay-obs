// The settings rows of the chat's sounds, each part of the group it belongs to.
public static class ChatSoundRows
{
	// For a message popping in.
	public static WidgetProperty[] Enter(ChatWidget widget, WidgetActions actions)
	{
		ChatSound sound = widget.Sound;
		return [
			new SoundProperty("Sound", () => sound.SoundFile,
				file => actions.SetSetting(widget, sound, ChatSound.PropertyName.SoundFile, file),
				() => sound.Volume),
			Volume(widget, actions, "Sound volume", ChatSound.PropertyName.Volume),
			ChatRows.Number(widget, actions, sound, "Sound cooldown in seconds (0 is off)",
				ChatSound.PropertyName.Cooldown, 0, ChatSound.MaxCooldown, 1, 0),
		];
	}

	// For each letter the typewriter types.
	public static WidgetProperty[] Letter(ChatWidget widget, WidgetActions actions)
	{
		ChatSound sound = widget.Sound;
		return [
			new SoundProperty("Letter sound", () => sound.LetterSoundFile,
				file => actions.SetSetting(widget, sound, ChatSound.PropertyName.LetterSoundFile, file),
				() => sound.LetterVolume),
			Volume(widget, actions, "Letter sound volume", ChatSound.PropertyName.LetterVolume),
			Every(widget, actions),
		];
	}

	// A whole number, so not one of ChatRows' rows.
	private static NumberProperty Every(ChatWidget widget, WidgetActions actions)
	{
		ChatSound sound = widget.Sound;
		return new NumberProperty("Letter sound every X letters", 1, ChatSound.MaxLetterEvery, 1,
			() => sound.LetterEvery,
			(value, scrolled) => actions.SetSetting(widget, sound, ChatSound.PropertyName.LetterEvery,
				(int)value, scrolled),
			Reset: 1, Preview: value => sound.LetterEvery = (int)value);
	}

	private static NumberProperty Volume(ChatWidget widget, WidgetActions actions,
		string label, Godot.StringName property)
	{
		ChatSound sound = widget.Sound;
		return new NumberProperty(label, 0, 1, 0.01, () => sound.Get(property).AsSingle(),
			(value, scrolled) => actions.SetSetting(widget, sound, property, (float)value, scrolled),
			Reset: 1, Preview: value => sound.Set(property, (float)value));
	}
}
