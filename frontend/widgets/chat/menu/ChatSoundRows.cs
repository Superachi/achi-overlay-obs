// The settings rows of the chat's sounds, each part of the group it belongs to.
public static class ChatSoundRows
{
	// For a message popping in.
	public static WidgetProperty[] Enter(ChatWidget widget, WidgetActions actions)
	{
		return [
			Sound(widget, actions, "Sound", widget.Sound.Enter),
			Volume(widget, actions, "Sound volume", widget.Sound.Enter),
			ChatRows.Number(widget, actions, widget.Sound, "Sound cooldown in seconds (0 is off)",
				ChatSound.PropertyName.Cooldown, 0, ChatSound.MaxCooldown, 1, 0),
		];
	}

	// For each letter the typewriter types.
	public static WidgetProperty[] Letter(ChatWidget widget, WidgetActions actions)
	{
		return [
			Sound(widget, actions, "Letter sound", widget.Sound.Letter),
			Volume(widget, actions, "Letter sound volume", widget.Sound.Letter),
			Every(widget, actions),
		];
	}

	private static SoundProperty Sound(ChatWidget widget, WidgetActions actions,
		string label, SoundSettings sound)
	{
		return new SoundProperty(label, sound, file =>
			actions.SetSetting(widget, sound, SoundSettings.PropertyName.FileName, file));
	}

	private static NumberProperty Volume(ChatWidget widget, WidgetActions actions,
		string label, SoundSettings sound)
	{
		return ChatRows.Number(widget, actions, sound, label,
			SoundSettings.PropertyName.Volume, 0, 1, 0.01, 1);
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
}
