using Godot;

// The settings rows of the colour shift.
public static partial class TextAnimationRows
{
	private static ConfigGroup ColourShift(OverlayWidget widget, WidgetActions actions,
		TextAnimation animation, TextAnimation defaults)
	{
		ColorProperty Colour(string label, string tooltip, StringName property, Color reset) =>
			new(label, () => animation.Get(property).AsColor(),
				value => actions.SetSetting(widget, animation, property, value),
				value => animation.Set(property, value), reset)
			{
				Tooltip = tooltip,
				Shown = () => animation.ShiftMode == TextAnimation.Gradient,
			};

		return new ConfigGroup("Colour shift", [
			Switch(widget, actions, animation, "Colour shift", "Colours travel along the text.",
				TextAnimation.PropertyName.ColourShift, defaults.ColourShift),
			Switch(widget, actions, animation, "Letters", "Shifts the colour of the letters.",
				TextAnimation.PropertyName.ShiftLetters, true),
			Switch(widget, actions, animation, "Outline",
				"Shifts the colour of the outline, if the text has one.",
				TextAnimation.PropertyName.ShiftOutline),
			new ChoiceProperty("Mode", ["Rainbow", "Gradient"], () => animation.ShiftMode,
				mode => actions.SetSetting(widget, animation, TextAnimation.PropertyName.ShiftMode,
					mode),
				Reset: TextAnimation.Rainbow)
			{
				Tooltip = "All colours of the rainbow, or a blend of two colours.",
			},
			Colour("First colour", "One end of the blend.",
				TextAnimation.PropertyName.ShiftFrom, TextAnimation.DefaultShiftFrom),
			Colour("Second colour", "The other end of the blend.",
				TextAnimation.PropertyName.ShiftTo, TextAnimation.DefaultShiftTo),
			Number(widget, actions, animation, "Speed",
				"How many times a second the colours come round. 0 keeps them still.",
				TextAnimation.PropertyName.ShiftSpeed, 0, TextAnimation.MaxShiftSpeed, 0.1,
				TextAnimation.DefaultShiftSpeed),
			Number(widget, actions, animation, "Spread",
				"How different neighbouring letters are. 0 colours them all the same.",
				TextAnimation.PropertyName.ShiftSpread, 0, TextAnimation.MaxSpread, 0.01,
				TextAnimation.DefaultShiftSpread),
		]);
	}
}
