using Godot;

// The pages of the chat's config menu.
public static class ChatTabs
{
	public static ConfigTab[] Create(ChatWidget widget, WidgetActions actions)
	{
		return [
			new ConfigTab("Panel", Panel(widget, actions), "The chat as a whole"),
			new ConfigTab("Message card", Card(widget, actions), "The box around each message"),
			new ConfigTab("Message content", Content(widget, actions), "What is in the box"),
			new ConfigTab("All", All(widget, actions), "Everything in this widget together"),
			new ConfigTab("Test", Test(widget), "Made-up messages, to try the looks"),
		];
	}

	private static ConfigGroup[] Test(ChatWidget widget)
	{
		return [
			new ConfigGroup(null, [
				new ButtonProperty("Send test message", widget.SendTestMessage),
				AutoTest(widget),
			]),
		];
	}

	private static ConfigGroup[] Panel(ChatWidget widget, WidgetActions actions)
	{
		return [
			new ConfigGroup(null, [actions.ChannelProperty()]),
			new ConfigGroup("Flow", [
				MaxMessages(widget, actions),
				Scrolling(widget, actions),
				LeavingCards(widget, actions),
			]),
			new ConfigGroup("Background", [
				Colour(widget, actions, ChatStyle.PropertyName.BackgroundColor,
					ChatStyle.DefaultBackgroundColor),
				Fraction(widget, actions, "Transparency",
					ChatStyle.PropertyName.BackgroundTransparency, reset: 1),
				Fraction(widget, actions, "Dim", ChatStyle.PropertyName.BackgroundDim, reset: 0),
			]),
		];
	}

	// Not a setting of the chat's looks, so there is nothing to save or undo.
	private static NumberProperty AutoTest(ChatWidget widget)
	{
		return new NumberProperty("Test message every X seconds (0 is off)",
			0, ChatWidget.MaxTestInterval, 0.1,
			() => widget.TestInterval, (value, _) => widget.TestInterval = value,
			Reset: 0, Preview: value => widget.TestInterval = value);
	}

	private static ConfigGroup[] Card(ChatWidget widget, WidgetActions actions)
	{
		return [
			new ConfigGroup(null, [
				Colour(widget, actions, ChatStyle.PropertyName.CardColor, ChatStyle.DefaultCardColor),
				Fraction(widget, actions, "Transparency", ChatStyle.PropertyName.CardTransparency,
					ChatStyle.DefaultCardTransparency),
			]),
			new ConfigGroup("Time to live", [
				TimeToLive(widget, actions),
			]),
			new ConfigGroup("Enter",
				ChatMotionRows.Create(widget, actions, widget.Style.Enter, "Slide from")),
			new ConfigGroup("Leave",
				ChatMotionRows.Create(widget, actions, widget.Style.Leave, "Slide to")),
		];
	}

	private static ConfigGroup[] Content(ChatWidget widget, WidgetActions actions)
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
			Toggle(widget, actions, "Bold", bold, reset: true),
			Toggle(widget, actions, "Italic", italic, reset: false),
		];
	}

	private static ToggleProperty Toggle(ChatWidget widget, WidgetActions actions,
		string label, StringName property, bool reset)
	{
		ChatStyle style = widget.Style;
		return new ToggleProperty(label, () => style.Get(property).AsBool(),
			on => actions.SetSetting(widget, style, property, on), reset);
	}

	private static ColorProperty Colour(ChatWidget widget, WidgetActions actions,
		StringName property, Color reset)
	{
		ChatStyle style = widget.Style;
		return new ColorProperty("Colour", () => style.Get(property).AsColor(),
			value => actions.SetSetting(widget, style, property, value), reset);
	}

	private static ConfigGroup[] All(ChatWidget widget, WidgetActions actions)
	{
		return [
			new ConfigGroup("Size", [actions.ScaleProperty(widget), .. actions.SizeProperties(widget)]),
			new ConfigGroup("Effects", [
				.. actions.TransparencyProperties(widget),
				actions.DimProperty(widget),
			]),
		];
	}

	// A number from 0 to 1, such as a transparency.
	private static NumberProperty Fraction(ChatWidget widget, WidgetActions actions,
		string label, StringName property, float reset)
	{
		return Number(widget, actions, widget.Style, label, property, 0, 1, 0.01, reset);
	}

	private static ChoiceProperty Scrolling(ChatWidget widget, WidgetActions actions)
	{
		ChatStyle style = widget.Style;
		return new ChoiceProperty("Scrolling", ["Instant", "Smooth"],
			() => style.SmoothScrolling ? 1 : 0,
			choice => actions.SetSetting(widget, style, ChatStyle.PropertyName.SmoothScrolling,
				choice == 1), Reset: 0);
	}

	private static ChoiceProperty LeavingCards(ChatWidget widget, WidgetActions actions)
	{
		ChatStyle style = widget.Style;
		return new ChoiceProperty("Leaving cards", ["Move along", "Stay in place"],
			() => style.LeavingStaysPut ? 1 : 0,
			choice => actions.SetSetting(widget, style, ChatStyle.PropertyName.LeavingStaysPut,
				choice == 1), Reset: 0);
	}

	// No slider, for the same reason as max messages below.
	private static NumberProperty TimeToLive(ChatWidget widget, WidgetActions actions)
	{
		ChatStyle style = widget.Style;
		return new NumberProperty("Seconds (0 is forever)", 0, ChatStyle.MaxTimeToLive, 1,
			() => style.TimeToLive,
			(value, scrolled) => actions.SetSetting(widget, style, ChatStyle.PropertyName.TimeToLive,
				(float)value, scrolled),
			Reset: 0);
	}

	// No slider: previewing a low number would remove messages for good.
	private static NumberProperty MaxMessages(ChatWidget widget, WidgetActions actions)
	{
		ChatStyle style = widget.Style;
		return new NumberProperty("Max messages", ChatStyle.MinMessages, ChatStyle.MostMessages, 1,
			() => style.MaxMessages,
			(value, scrolled) => actions.SetSetting(widget, style, ChatStyle.PropertyName.MaxMessages,
				(int)value, scrolled),
			Reset: ChatStyle.DefaultMaxMessages);
	}

	// With a slider, so only for what is safe to preview.
	public static NumberProperty Number(ChatWidget widget, WidgetActions actions,
		GodotObject settings, string label, StringName property, double min, double max,
		double step, float reset)
	{
		return new NumberProperty(label, min, max, step,
			() => settings.Get(property).AsSingle(),
			(value, scrolled) => actions.SetSetting(widget, settings, property, (float)value, scrolled),
			Reset: reset, Preview: value => settings.Set(property, (float)value));
	}
}
