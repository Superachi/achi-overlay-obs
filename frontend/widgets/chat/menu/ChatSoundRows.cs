// The settings rows of the chat's sounds, each part of the group it belongs to.
public static class ChatSoundRows
{
	// For a message popping in.
	public static WidgetProperty[] Enter(ChatWidget widget, WidgetActions actions)
	{
		return [
			SoundRow.Create(widget, actions, "Sound", "A sound played when a message appears.",
				widget.Sound.Enter),
			ChatRows.Number(widget, actions, widget.Sound,
				"Play after X seconds without messages (0 is always)",
				"Only play the sound if chat was quiet for this many seconds.",
				ChatSound.PropertyName.Quiet, 0, ChatSound.MaxQuiet, 1, 0),
		];
	}

	// For each letter the typewriter types.
	public static WidgetProperty[] Letter(ChatWidget widget, WidgetActions actions)
	{
		return [
			SoundRow.Create(widget, actions, "Letter sound",
				"A sound played while letters are typed.", widget.Sound.Letter),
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
			Reset: 1, Preview: value => sound.LetterEvery = (int)value)
		{
			Tooltip = "1 plays it for every letter, 3 for every third.",
		};
	}
}
