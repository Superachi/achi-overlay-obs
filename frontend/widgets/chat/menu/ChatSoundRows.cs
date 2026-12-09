// The settings rows of the chat's sounds, each part of the group it belongs to.
public static class ChatSoundRows
{
	// For a message popping in.
	public static WidgetProperty[] Enter(OverlayWidget widget, WidgetActions actions,
		ChatSound sound)
	{
		return [
			SoundRow.Create(widget, actions, "Sound", "A sound played when a message appears.",
				sound.Enter),
			Quiet(widget, actions, sound),
		];
	}

	public static NumberProperty Quiet(OverlayWidget widget, WidgetActions actions, ChatSound sound)
	{
		return ChatRows.Number(widget, actions, sound,
			"Play after X seconds without messages (0 is always)",
			"Only play the sound if chat was quiet for this many seconds.",
			ChatSound.PropertyName.Quiet, 0, ChatSound.MaxQuiet, 1, 0);
	}
}
