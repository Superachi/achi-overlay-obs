using Godot;

// The pages of the dialogue widget's config menu.
public static class DialogueTabs
{
	public static ConfigTab[] Create(DialogueWidget widget, WidgetActions actions)
	{
		return [
			new ConfigTab("Dialogue", Dialogue(widget, actions), "Messages, one at a time"),
			new ConfigTab("Widget", ChatTabs.Widget(widget, actions),
				"Everything in this widget together"),
			new ConfigTab("Test", ChatTestTab.Create(widget.Tester), "Made-up messages, to try it"),
		];
	}

	private static ConfigGroup[] Dialogue(DialogueWidget widget, WidgetActions actions)
	{
		DialogueSettings settings = widget.Settings;
		return [
			new ConfigGroup(null, [actions.ChannelProperty(), actions.UseMyChannelProperty()]),
			new ConfigGroup("Time on screen", [
				Number(widget, actions, "Base time",
					"Seconds every message gets, before its letters are counted.",
					DialogueSettings.PropertyName.BaseTime, 0, DialogueSettings.MaxBaseTime, 0.5,
					DialogueSettings.DefaultBaseTime),
				Number(widget, actions, "Time per letter",
					"Seconds added for each letter. An emote counts as one letter.",
					DialogueSettings.PropertyName.TimePerLetter, 0, DialogueSettings.MaxTimePerLetter,
					0.01, DialogueSettings.DefaultTimePerLetter),
				Number(widget, actions, "Min time",
					"A message stays at least this many seconds, also after its last letter is typed.",
					DialogueSettings.PropertyName.MinTime, DialogueSettings.LeastTime,
					DialogueSettings.MostTime, 0.5, DialogueSettings.DefaultMinTime),
				Number(widget, actions, "Max time",
					"A message stays at most this many seconds. A slowly typed one can stay longer.",
					DialogueSettings.PropertyName.MaxTime, DialogueSettings.LeastTime,
					DialogueSettings.MostTime, 0.5, DialogueSettings.DefaultMaxTime),
			]),
			new ConfigGroup("Queue", [
				MaxQueue(widget, actions),
				Number(widget, actions, "Between messages",
					"Seconds the box is empty between two messages.",
					DialogueSettings.PropertyName.Gap, 0, DialogueSettings.MaxGap, 0.1,
					DialogueSettings.DefaultGap),
				new ToggleProperty("Hide when empty", () => settings.HideWhenEmpty,
					on => actions.SetSetting(widget, settings,
						DialogueSettings.PropertyName.HideWhenEmpty, on), Reset: true)
				{
					Tooltip = "On: the box leaves when no message is left. Off: it stays, empty.",
				},
			]),
			new ConfigGroup("Typewriter", [
				ChatRows.Number(widget, actions, widget.Style, "Letters a second (0 is off)",
					"Types messages out letter by letter, at this speed.",
					ChatStyle.PropertyName.TypewriterSpeed, 0, ChatStyle.MaxTypewriterSpeed, 1,
					DialogueWidget.DefaultTypewriterSpeed),
				.. ChatSoundRows.Letter(widget, actions, widget.Sound),
			]),
			new ConfigGroup("Enter and leave", [
				ChatMotionWindow.Create(widget, actions, widget.Style),
				.. ChatSoundRows.Enter(widget, actions, widget.Sound),
			]),
		];
	}

	private static NumberProperty Number(DialogueWidget widget, WidgetActions actions, string label,
		string tooltip, StringName property, double min, double max, double step, float reset)
	{
		return ChatRows.Number(widget, actions, widget.Settings, label, tooltip, property, min, max,
			step, reset);
	}

	// No slider: previewing a low number would drop waiting messages for good.
	private static NumberProperty MaxQueue(DialogueWidget widget, WidgetActions actions)
	{
		DialogueSettings settings = widget.Settings;
		return new NumberProperty("Max queue", DialogueSettings.LeastQueue,
			DialogueSettings.MostQueue, 1, () => settings.MaxQueue,
			(value, scrolled) => actions.SetSetting(widget, settings,
				DialogueSettings.PropertyName.MaxQueue, (int)value, scrolled),
			Reset: DialogueSettings.DefaultMaxQueue)
		{
			Tooltip = "The most messages waiting. When full, the oldest one is skipped.",
		};
	}
}
