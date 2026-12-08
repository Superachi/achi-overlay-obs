// What is in a message's box. Also for other widgets that show chat messages.
public static class ChatContentTab
{
	// typewriterSpeed is the widget's own speed when new.
	public static ConfigGroup[] Create(OverlayWidget widget, WidgetActions actions, ChatStyle style,
		float typewriterSpeed = 0)
	{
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
				ChatRows.Toggle(widget, actions, style, "One colour for all names",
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
				ChatRows.Fraction(widget, actions, style, "Match name colour",
					"Tints the message towards the sender's name colour. 1 is the same colour.",
					ChatStyle.PropertyName.TextNameMix, 0),
			]),
			new ConfigGroup("Emotes", [
				ChatRows.Toggle(widget, actions, style, "Emotes as pictures",
					"Shows Twitch emotes such as Kappa as pictures. Off shows them as words.",
					ChatStyle.PropertyName.Emotes, reset: true),
			]),
			.. TypewriterRows.Groups(widget, actions, style.Typewriter, typewriterSpeed),
			new ConfigGroup("Highlights", [
				ChatRows.Toggle(widget, actions, style, "Highlight words",
					"Turns colouring of certain words on or off.", ChatStyle.PropertyName.HighlightsOn,
					reset: true),
				new TextProperty("Words", () => style.HighlightWords,
					words => actions.SetSetting(widget, style, ChatStyle.PropertyName.HighlightWords,
						words),
					Multiline: true)
				{
					Tooltip = "Words to colour. Separate them with commas, such as: hello, gg, good game",
				},
				ChatRows.Colour(widget, actions, style, "The colour highlighted words get.",
					ChatStyle.PropertyName.HighlightColor, ChatStyle.DefaultHighlightColor),
				TextAnimationWindow.Create(widget, actions, style.WordLetters, "Highlight animation",
					"Looping animations of the letters in highlighted words, in a window of its own."),
			]),
		];
	}

	// No slider for the size: previewing large text would remove messages for good.
	// No underline or strikethrough: a name beside the text shares its label.
	private static WidgetProperty[] Text(OverlayWidget widget, WidgetActions actions, TextStyle text,
		TextStyle defaults, string colourTooltip)
	{
		return TextStyleRows.Create(text,
			(property, value, scrolled) => actions.SetSetting(widget, text, property, value, scrolled),
			options: new TextStyleRowOptions(ChatStyle.MaxFontSize, SizePreview: false,
				Lines: false, defaults, colourTooltip));
	}
}
