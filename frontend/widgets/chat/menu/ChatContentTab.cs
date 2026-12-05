using Godot;

// What is in a message's box.
public static class ChatContentTab
{
	public static ConfigGroup[] Create(ChatWidget widget, WidgetActions actions)
	{
		ChatStyle style = widget.Style;
		return [
			new ConfigGroup(null, [
				new ChoiceProperty("Name position", ["Beside", "Above"], () => style.NameBeside ? 0 : 1,
					choice => actions.SetSetting(widget, style, ChatStyle.PropertyName.NameBeside,
						choice == 0), Reset: 1),
				new ToggleProperty("Role icon", () => style.RoleIcon,
					on => actions.SetSetting(widget, style, ChatStyle.PropertyName.RoleIcon, on),
					Reset: true),
			]),
			new ConfigGroup("Name font", [
				.. Fonts(widget, actions, ChatStyle.PropertyName.NameSize,
					ChatStyle.PropertyName.NameBold, ChatStyle.PropertyName.NameItalic,
					ChatStyle.DefaultNameSize),
				new ChoiceProperty("Capitals", ["All caps", "Original"], () => style.NameCaps ? 0 : 1,
					choice => actions.SetSetting(widget, style, ChatStyle.PropertyName.NameCaps,
						choice == 0), Reset: 0),
				ChatRows.Toggle(widget, actions, "One colour for all names",
					ChatStyle.PropertyName.OneNameColor, reset: false),
				ChatRows.Colour(widget, actions, ChatStyle.PropertyName.NameColor,
					ChatStyle.DefaultNameColor),
				.. Outline(widget, actions, style.NameOutline),
			]),
			new ConfigGroup("Message font", [
				.. Fonts(widget, actions, ChatStyle.PropertyName.TextSize,
					ChatStyle.PropertyName.TextBold, ChatStyle.PropertyName.TextItalic,
					ChatStyle.DefaultTextSize),
				ChatRows.Colour(widget, actions, ChatStyle.PropertyName.TextColor,
					ChatStyle.DefaultTextColor),
				ChatRows.Fraction(widget, actions, "Match name colour",
					ChatStyle.PropertyName.TextNameMix, 0),
				.. Outline(widget, actions, style.TextOutline),
			]),
			new ConfigGroup("Typewriter", [
				ChatRows.Number(widget, actions, style, "Letters a second (0 is off)",
					ChatStyle.PropertyName.TypewriterSpeed, 0, ChatStyle.MaxTypewriterSpeed, 1, 0),
				new ChoiceProperty("Letters not yet typed", ["Hidden", "Random letters", "Binary"],
					() => style.TypewriterUntyped,
					choice => actions.SetSetting(widget, style,
						ChatStyle.PropertyName.TypewriterUntyped, choice),
					Reset: (int)Untyped.Hidden),
				.. ChatSoundRows.Letter(widget, actions),
			]),
			new ConfigGroup("Bobbing", [
				ChatRows.Number(widget, actions, style, "Height (0 is off)",
					ChatStyle.PropertyName.BobHeight, 0, ChatStyle.MaxBobHeight, 1, 0),
				ChatRows.Number(widget, actions, style, "Speed", ChatStyle.PropertyName.BobSpeed,
					1, ChatStyle.MaxBobSpeed, 0.5, ChatStyle.DefaultBobSpeed),
				ChatRows.Number(widget, actions, style, "Delay between letters (without typewriter)",
					ChatStyle.PropertyName.BobDelay, 0, ChatStyle.MaxBobDelay, 0.01,
					ChatStyle.DefaultBobDelay),
			]),
			new ConfigGroup("Highlights", [
				ChatRows.Toggle(widget, actions, "Highlight words", ChatStyle.PropertyName.HighlightsOn,
					reset: true),
				new TextProperty("Words", () => style.HighlightWords,
					words => actions.SetSetting(widget, style, ChatStyle.PropertyName.HighlightWords,
						words),
					Multiline: true)
				{
					Tooltip = "Words to colour. Separate them with commas, such as: hello, gg, good game",
				},
				ChatRows.Colour(widget, actions, ChatStyle.PropertyName.HighlightColor,
					ChatStyle.DefaultHighlightColor),
			]),
		];
	}

	private static WidgetProperty[] Outline(ChatWidget widget, WidgetActions actions,
		ChatOutline outline)
	{
		return [
			new ToggleProperty("Outline", () => outline.On,
				on => actions.SetSetting(widget, outline, ChatOutline.PropertyName.On, on),
				Reset: false),
			ChatRows.Number(widget, actions, outline, "Outline thickness",
				ChatOutline.PropertyName.Size, ChatOutline.MinSize, ChatOutline.MaxSize, 1,
				ChatOutline.DefaultSize),
		];
	}

	// No slider for the size: previewing large text would remove messages for good.
	private static WidgetProperty[] Fonts(ChatWidget widget, WidgetActions actions,
		StringName size, StringName bold, StringName italic, int defaultSize)
	{
		ChatStyle style = widget.Style;
		return [
			new NumberProperty("Size", ChatStyle.MinFontSize, ChatStyle.MaxFontSize, 1,
				() => style.Get(size).AsInt32(),
				(value, scrolled) => actions.SetSetting(widget, style, size, (int)value, scrolled),
				Reset: defaultSize),
			ChatRows.Toggle(widget, actions, "Bold", bold, reset: true),
			ChatRows.Toggle(widget, actions, "Italic", italic, reset: false),
		];
	}
}
