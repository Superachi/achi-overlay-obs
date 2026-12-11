using Godot;

// The pages of the dialogue widget's config menu. Most rows are the chat's, sorted for a
// widget that shows one message.
public static class DialogueTabs
{
	public static ConfigTab[] Create(DialogueWidget widget, WidgetActions actions)
	{
		return [
			new ConfigTab("Dialogue", Dialogue(widget, actions), "When and how long messages show"),
			new ConfigTab("Box", Box(widget, actions), "The box around the message"),
			new ConfigTab("Text", Text(widget, actions), "Names and messages"),
			new ConfigTab("Typing", Typing(widget, actions), "How a message appears, letter by letter"),
			new ConfigTab("Avatar", Avatar(widget, actions), "The sender's Twitch picture"),
			new ConfigTab("Badges", Badges(widget, actions), "The small extras beside the name"),
			new ConfigTab("Sounds", Sounds(widget, actions), "Everything you hear"),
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
				new ToggleProperty("Hide when empty", () => settings.HideWhenEmpty,
					on => actions.SetSetting(widget, settings,
						DialogueSettings.PropertyName.HideWhenEmpty, on), Reset: true)
				{
					Tooltip = "On: the box leaves when no message is left. Off: it stays, empty.",
				},
			]),
		];
	}

	// The chat's card settings that make sense for a single box.
	private static ConfigGroup[] Box(DialogueWidget widget, WidgetActions actions)
	{
		return [
			new ConfigGroup("Box", [
				ChatCardTab.BoxWindow(widget, actions, widget.Style),
				.. ChatCardTab.BoxContent(widget, actions, widget.Style),
			]),
			new ConfigGroup("Enter and leave", [
				ChatMotionWindow.Create(widget, actions, widget.Style),
				.. AccentRows.Create(widget, actions, widget.Accent, "Next message motion"),
			]),
		];
	}

	private static ConfigGroup[] Text(DialogueWidget widget, WidgetActions actions)
	{
		ChatStyle style = widget.Style;
		return [
			new ConfigGroup(null, [ChatContentTab.NamePosition(widget, actions, style)]),
			ChatContentTab.NameFont(widget, actions, style),
			ChatContentTab.MessageFont(widget, actions, style),
			ChatContentTab.Emotes(widget, actions, style),
			ChatContentTab.Highlights(widget, actions, style),
		];
	}

	private static ConfigGroup[] Typing(DialogueWidget widget, WidgetActions actions)
	{
		TypewriterStyle typewriter = widget.Style.Typewriter;
		return [
			new ConfigGroup("Typewriter", TypewriterRows.Typing(widget, actions, typewriter,
				DialogueWidget.DefaultTypewriterSpeed)),
			TypewriterRows.Bobbing(widget, actions, typewriter),
		];
	}

	private static ConfigGroup[] Avatar(DialogueWidget widget, WidgetActions actions)
	{
		AvatarStyle avatar = widget.Avatar;
		System.Func<bool> shown = () => avatar.Show;
		return [
			new ConfigGroup(null, [
				new ToggleProperty("Show avatar", () => avatar.Show,
					on => actions.SetSetting(widget, avatar, AvatarStyle.PropertyName.Show, on),
					Reset: false)
				{
					Tooltip = "Shows the sender's Twitch avatar. Needs a Twitch login: without " +
						"one, messages show without it.",
				},
			]),
			new ConfigGroup("Look", [
				// Two rows, one shown: there is no line to join with the name beside the text.
				Position(widget, actions, nameBeside: false),
				Position(widget, actions, nameBeside: true),
				WholeNumber(widget, actions, avatar, "Size", AvatarStyle.PropertyName.Size,
					AvatarStyle.MinSize, AvatarStyle.MaxSize, AvatarStyle.DefaultSize,
					"How big the avatar is, in pixels on a side.", shown),
				WholeNumber(widget, actions, avatar, "Spacing", AvatarStyle.PropertyName.Spacing,
					0, AvatarStyle.MaxSpacing, AvatarStyle.DefaultSpacing,
					"The space between the avatar and the text, in pixels.", shown),
				ChatRows.Number(widget, actions, avatar, "Roundness",
					"0 is a square, 1 is a circle.", AvatarStyle.PropertyName.Roundness, 0, 1, 0.01,
					1) with { Shown = shown },
			]),
		];
	}

	private static ChoiceProperty Position(DialogueWidget widget, WidgetActions actions,
		bool nameBeside)
	{
		AvatarStyle avatar = widget.Avatar;
		string[] choices = ["Left", "Right", "Above", "Below", "Left of name", "Right of name"];
		if (nameBeside)
			choices = choices[..(int)AccessorySide.NameLeft];

		return new ChoiceProperty("Position", choices,
			// A name position that is not on offer counts as Left, as the card shows it.
			() => avatar.Side < choices.Length ? avatar.Side : (int)AccessorySide.Left,
			side => actions.SetSetting(widget, avatar, AvatarStyle.PropertyName.Side, side),
			Reset: (int)AccessorySide.Left)
		{
			Tooltip = "Where the avatar is: beside the name and text, or on the name's line " +
				"while the name is above. Flipping the widget swaps left and right.",
			Shown = () => avatar.Show && widget.Style.NameBeside == nameBeside,
		};
	}

	private static NumberProperty WholeNumber(DialogueWidget widget, WidgetActions actions,
		AvatarStyle avatar, string label, StringName property, int min, int max, int reset,
		string tooltip, System.Func<bool> shown)
	{
		return new NumberProperty(label, min, max, 1, () => avatar.Get(property).AsInt32(),
			(value, scrolled) => actions.SetSetting(widget, avatar, property, (int)value, scrolled),
			Reset: reset, Preview: value => avatar.Set(property, (int)value))
		{
			Tooltip = tooltip,
			Shown = shown,
		};
	}

	private static ConfigGroup[] Badges(DialogueWidget widget, WidgetActions actions)
	{
		RemainingBadgeStyle badge = widget.Badge;
		return [
			new ConfigGroup("Role", [ChatContentTab.RoleIcon(widget, actions, widget.Style)]),
			new ConfigGroup("Remaining messages", [
				new ChoiceProperty("Show", ["Off", "X", "X of Y"], () => badge.Shown,
					choice => actions.SetSetting(widget, badge, RemainingBadgeStyle.PropertyName.Shown,
						choice), Reset: (int)RemainingShown.Off)
				{
					Tooltip = "X: messages still waiting. X of Y: waiting, out of all since the box " +
						"was last empty.",
				},
				RectangleWindow.Create(widget, actions, badge.Box, "Badge box",
					"Colour or texture and corners of the badge, in a window of its own.",
					RemainingBadgeStyle.NewBox()),
			]),
			new ConfigGroup("Remaining messages font", TextStyleRows.Create(badge.Text,
				(property, value, scrolled) =>
					actions.SetSetting(widget, badge.Text, property, value, scrolled),
				options: new TextStyleRowOptions(ChatStyle.MaxFontSize,
					Defaults: RemainingBadgeStyle.NewText()))),
		];
	}

	private static ConfigGroup[] Sounds(DialogueWidget widget, WidgetActions actions)
	{
		return [
			new ConfigGroup("First message", [
				SoundRow.Create(widget, actions, "First message sound",
					"Played when a message appears while none was shown or waiting.",
					widget.Sound.Enter),
				ChatSoundRows.Quiet(widget, actions, widget.Sound),
			]),
			new ConfigGroup("Every message", [
				SoundRow.Create(widget, actions, "Every message sound",
					"Played at the start of every message, the first one too.", widget.Sound.Each),
			]),
			new ConfigGroup("Typing", TypewriterRows.Sound(widget, actions, widget.Style.Typewriter)),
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
