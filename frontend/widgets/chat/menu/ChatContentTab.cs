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
			]),
			new ConfigGroup("Message font", Fonts(widget, actions, ChatStyle.PropertyName.TextSize,
				ChatStyle.PropertyName.TextBold, ChatStyle.PropertyName.TextItalic,
				ChatStyle.DefaultTextSize)),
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
