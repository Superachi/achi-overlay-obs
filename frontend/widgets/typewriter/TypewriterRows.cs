// The settings rows of a TypewriterStyle, for any widget.
public static class TypewriterRows
{
	// speedReset is the widget's own speed when new.
	public static ConfigGroup[] Groups(OverlayWidget widget, WidgetActions actions,
		TypewriterStyle style, float speedReset = 0)
	{
		return [
			new ConfigGroup("Typewriter", [
				.. Typing(widget, actions, style, speedReset),
				.. Sound(widget, actions, style),
			]),
			Bobbing(widget, actions, style),
		];
	}

	// These three are for a menu that places them itself, such as sounds apart.
	public static WidgetProperty[] Typing(OverlayWidget widget, WidgetActions actions,
		TypewriterStyle style, float speedReset = 0)
	{
		return [
			ChatRows.Number(widget, actions, style, "Letters a second (0 is off)",
				"Types messages out letter by letter, at this speed.",
				TypewriterStyle.PropertyName.Speed, 0, TypewriterStyle.MaxSpeed, 1, speedReset),
			new ChoiceProperty("Letters not yet typed", ["Hidden", "Random letters", "Binary"],
				() => style.UntypedLetters,
				choice => actions.SetSetting(widget, style,
					TypewriterStyle.PropertyName.UntypedLetters, choice),
				Reset: (int)Untyped.Hidden)
			{
				Tooltip = "What stands in for letters still to come: nothing, random letters or 0s and 1s.",
			},
		];
	}

	public static WidgetProperty[] Sound(OverlayWidget widget, WidgetActions actions,
		TypewriterStyle style)
	{
		return [
			SoundRow.Create(widget, actions, "Letter sound",
				"A sound played while letters are typed.", style.Sound),
			Every(widget, actions, style),
		];
	}

	public static ConfigGroup Bobbing(OverlayWidget widget, WidgetActions actions,
		TypewriterStyle style)
	{
		return new ConfigGroup("Bobbing", [
			ChatRows.Number(widget, actions, style, "Height (0 is off)",
				"Makes letters hop once. This is how high, in pixels.",
				TypewriterStyle.PropertyName.BobHeight, 0, TypewriterStyle.MaxBobHeight, 1, 0),
			ChatRows.Number(widget, actions, style, "Speed",
				"How quick each hop is. Higher is faster.", TypewriterStyle.PropertyName.BobSpeed,
				1, TypewriterStyle.MaxBobSpeed, 0.5, TypewriterStyle.DefaultBobSpeed),
			ChatRows.Number(widget, actions, style, "Delay between letters (without typewriter)",
				"The pause before the next letter hops, in seconds.",
				TypewriterStyle.PropertyName.BobDelay, 0, TypewriterStyle.MaxBobDelay, 0.01,
				TypewriterStyle.DefaultBobDelay),
		]);
	}

	// A whole number, so not one of ChatRows' rows.
	private static NumberProperty Every(OverlayWidget widget, WidgetActions actions,
		TypewriterStyle style)
	{
		return new NumberProperty("Letter sound every X letters", 1, TypewriterStyle.MaxSoundEvery,
			1, () => style.SoundEvery,
			(value, scrolled) => actions.SetSetting(widget, style,
				TypewriterStyle.PropertyName.SoundEvery, (int)value, scrolled),
			Reset: 1, Preview: value => style.SoundEvery = (int)value)
		{
			Tooltip = "1 plays it for every letter, 3 for every third.",
		};
	}
}
