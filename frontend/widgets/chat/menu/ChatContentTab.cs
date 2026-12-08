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
						choice == 0), Reset: 1)
				{
					Tooltip = "Puts the sender's name next to the message or above it.",
				},
				new ToggleProperty("Role icon", () => style.RoleIcon,
					on => actions.SetSetting(widget, style, ChatStyle.PropertyName.RoleIcon, on),
					Reset: true)
				{
					Tooltip = "Shows a small icon for roles such as moderator or subscriber.",
				},
			]),
			new ConfigGroup("Name font", [
				new ChoiceProperty("Capitals", ["All caps", "Original"], () => style.NameCaps ? 0 : 1,
					choice => actions.SetSetting(widget, style, ChatStyle.PropertyName.NameCaps,
						choice == 0), Reset: 0)
				{
					Tooltip = "Shows names in all capitals, or as people write them.",
				},
				ChatRows.Toggle(widget, actions, "One colour for all names",
					"Uses your colour for every name instead of each viewer's own.",
					ChatStyle.PropertyName.OneNameColor, reset: false),
				.. Text(widget, actions, style.NameText, ChatStyle.NewNameText(),
					"The colour for names, used when one colour for all names is on."),
				TextAnimationWindow.Create(widget, actions, style.NameLetters, "Name animation",
					"Looping animations of the letters in names, in a window of its own."),
			]),
			new ConfigGroup("Message font", [
				.. Text(widget, actions, style.MessageText, ChatStyle.NewMessageText(),
					"The colour of the message text."),
				ChatRows.Fraction(widget, actions, "Match name colour",
					"Tints the message towards the sender's name colour. 1 is the same colour.",
					ChatStyle.PropertyName.TextNameMix, 0),
			]),
			new ConfigGroup("Emotes", [
				ChatRows.Toggle(widget, actions, "Emotes as pictures",
					"Shows Twitch emotes such as Kappa as pictures. Off shows them as words.",
					ChatStyle.PropertyName.Emotes, reset: true),
			]),
			new ConfigGroup("Typewriter", [
				ChatRows.Number(widget, actions, style, "Letters a second (0 is off)",
					"Types messages out letter by letter, at this speed.",
					ChatStyle.PropertyName.TypewriterSpeed, 0, ChatStyle.MaxTypewriterSpeed, 1, 0),
				new ChoiceProperty("Letters not yet typed", ["Hidden", "Random letters", "Binary"],
					() => style.TypewriterUntyped,
					choice => actions.SetSetting(widget, style,
						ChatStyle.PropertyName.TypewriterUntyped, choice),
					Reset: (int)Untyped.Hidden)
				{
					Tooltip = "What stands in for letters still to come: nothing, random letters or 0s and 1s.",
				},
				.. ChatSoundRows.Letter(widget, actions, widget.Sound),
			]),
			new ConfigGroup("Bobbing", [
				ChatRows.Number(widget, actions, style, "Height (0 is off)",
					"Makes letters hop once. This is how high, in pixels.",
					ChatStyle.PropertyName.BobHeight, 0, ChatStyle.MaxBobHeight, 1, 0),
				ChatRows.Number(widget, actions, style, "Speed",
					"How quick each hop is. Higher is faster.", ChatStyle.PropertyName.BobSpeed,
					1, ChatStyle.MaxBobSpeed, 0.5, ChatStyle.DefaultBobSpeed),
				ChatRows.Number(widget, actions, style, "Delay between letters (without typewriter)",
					"The pause before the next letter hops, in seconds.",
					ChatStyle.PropertyName.BobDelay, 0, ChatStyle.MaxBobDelay, 0.01,
					ChatStyle.DefaultBobDelay),
			]),
			new ConfigGroup("Highlights", [
				ChatRows.Toggle(widget, actions, "Highlight words",
					"Turns colouring of certain words on or off.", ChatStyle.PropertyName.HighlightsOn,
					reset: true),
				new TextProperty("Words", () => style.HighlightWords,
					words => actions.SetSetting(widget, style, ChatStyle.PropertyName.HighlightWords,
						words),
					Multiline: true)
				{
					Tooltip = "Words to colour. Separate them with commas, such as: hello, gg, good game",
				},
				ChatRows.Colour(widget, actions, "The colour highlighted words get.",
					ChatStyle.PropertyName.HighlightColor, ChatStyle.DefaultHighlightColor),
				TextAnimationWindow.Create(widget, actions, style.WordLetters, "Highlight animation",
					"Looping animations of the letters in highlighted words, in a window of its own."),
			]),
		];
	}

	// No slider for the size: previewing large text would remove messages for good.
	// No underline or strikethrough: a name beside the text shares its label.
	private static WidgetProperty[] Text(ChatWidget widget, WidgetActions actions, TextStyle text,
		TextStyle defaults, string colourTooltip)
	{
		return TextStyleRows.Create(text,
			(property, value, scrolled) => actions.SetSetting(widget, text, property, value, scrolled),
			options: new TextStyleRowOptions(ChatStyle.MaxFontSize, SizePreview: false,
				Lines: false, defaults, colourTooltip));
	}
}
