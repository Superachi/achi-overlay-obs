using Godot;

// The settings rows of the letter animations, for any widget that has a TextAnimation.
public static partial class TextAnimationRows
{
	private static ToggleProperty Switch(OverlayWidget widget, WidgetActions actions,
		TextAnimation animation, string label, string tooltip, StringName property,
		bool reset = false)
	{
		return new ToggleProperty(label, () => animation.Get(property).AsBool(),
			on => actions.SetSetting(widget, animation, property, on), reset)
		{
			Tooltip = tooltip,
		};
	}

	private static NumberProperty Number(OverlayWidget widget, WidgetActions actions,
		TextAnimation animation, string label, string tooltip, StringName property, double min,
		double max, double step, float reset)
	{
		return new NumberProperty(label, min, max, step,
			() => animation.Get(property).AsSingle(),
			(value, scrolled) => actions.SetSetting(widget, animation, property, (float)value,
				scrolled),
			Reset: reset, Preview: value => animation.Set(property, (float)value))
		{
			Tooltip = tooltip,
		};
	}

	// One group per effect: its switch, then its numbers.
	public static ConfigGroup[] Create(OverlayWidget widget, WidgetActions actions,
		TextAnimation animation, TextAnimation defaults = null)
	{
		// What reset gives the switches and the bulge amount, for a widget with its own start.
		defaults ??= new TextAnimation();
		const float max = TextAnimation.MaxSpeed;
		return [
			new ConfigGroup("Hop", [
				Switch(widget, actions, animation, "Hop", "Letters hop one after another.",
					TextAnimation.PropertyName.Hop, defaults.Hop),
				Number(widget, actions, animation, "Height", "How high a letter hops, in pixels.",
					TextAnimation.PropertyName.HopHeight, 0, TextAnimation.MaxHeight, 1,
					TextAnimation.DefaultHopHeight),
				Number(widget, actions, animation, "Speed", "How many hops a second one letter makes.",
					TextAnimation.PropertyName.HopSpeed, 0.1, max, 0.1, TextAnimation.DefaultHopSpeed),
				Number(widget, actions, animation, "Delay",
					"Seconds between one letter's hop and the next one's.",
					TextAnimation.PropertyName.HopDelay, 0, TextAnimation.MaxDelay, 0.01,
					TextAnimation.DefaultHopDelay),
				Number(widget, actions, animation, "Pause",
					"Seconds of rest after the last letter has hopped, before the first hops again.",
					TextAnimation.PropertyName.HopPause, 0, TextAnimation.MaxPause, 0.1,
					TextAnimation.DefaultHopPause),
			]),
			new ConfigGroup("Wiggle", [
				Switch(widget, actions, animation, "Wiggle",
					"Letters rock a little, around their own middle.",
					TextAnimation.PropertyName.Wiggle, defaults.Wiggle),
				Number(widget, actions, animation, "Angle",
					"How far a letter turns to each side, in degrees.",
					TextAnimation.PropertyName.WiggleAngle, 0, TextAnimation.MaxAngle, 1,
					TextAnimation.DefaultWiggleAngle),
				Number(widget, actions, animation, "Speed", "How many swings a second.",
					TextAnimation.PropertyName.WiggleSpeed, 0.1, max, 0.1,
					TextAnimation.DefaultWiggleSpeed),
				Number(widget, actions, animation, "Delay",
					"Seconds between one letter's swing and the next one's. 0 moves them as one.",
					TextAnimation.PropertyName.WiggleDelay, 0, TextAnimation.MaxDelay, 0.01,
					TextAnimation.DefaultWiggleDelay),
			]),
			new ConfigGroup("Bulge", [
				Switch(widget, actions, animation, "Bulge", "Letters swell and shrink.",
					TextAnimation.PropertyName.Bulge, defaults.Bulge),
				Number(widget, actions, animation, "Amount",
					"How much a letter grows and shrinks. 0.3 is 30% either way.",
					TextAnimation.PropertyName.BulgeAmount, 0, TextAnimation.MaxAmount, 0.01,
					defaults.BulgeAmount),
				Number(widget, actions, animation, "Speed", "How many swells a second.",
					TextAnimation.PropertyName.BulgeSpeed, 0.1, max, 0.1,
					TextAnimation.DefaultBulgeSpeed),
				Number(widget, actions, animation, "Delay",
					"Seconds between one letter's swell and the next one's. 0 moves them as one.",
					TextAnimation.PropertyName.BulgeDelay, 0, TextAnimation.MaxDelay, 0.01,
					TextAnimation.DefaultBulgeDelay),
			]),
			new ConfigGroup("Shake", [
				Switch(widget, actions, animation, "Shake", "Letters jitter, each on its own.",
					TextAnimation.PropertyName.Shake, defaults.Shake),
				Number(widget, actions, animation, "Strength",
					"The furthest a letter jumps from its place, in pixels.",
					TextAnimation.PropertyName.ShakeStrength, 0, TextAnimation.MaxDistance, 1,
					TextAnimation.DefaultShakeStrength),
				Number(widget, actions, animation, "Speed", "How many jumps a second.",
					TextAnimation.PropertyName.ShakeSpeed, 1, TextAnimation.MaxJumps, 1,
					TextAnimation.DefaultShakeSpeed),
				Number(widget, actions, animation, "Soft follow",
					"How fast letters ease towards each new spot. Lower is softer; 0 is off.",
					TextAnimation.PropertyName.ShakeFollow, 0, TextAnimation.MaxFollow, 0.5, 0),
			]),
			new ConfigGroup("Wobble", [
				Switch(widget, actions, animation, "Wobble",
					"Letters drift smoothly around their place.",
					TextAnimation.PropertyName.Wobble, defaults.Wobble),
				Number(widget, actions, animation, "Radius",
					"The furthest a letter drifts from its place, in pixels.",
					TextAnimation.PropertyName.WobbleRadius, 0, TextAnimation.MaxDistance, 1,
					TextAnimation.DefaultWobbleRadius),
				Number(widget, actions, animation, "Speed", "How fast a letter drifts.",
					TextAnimation.PropertyName.WobbleSpeed, 0.1, max, 0.1,
					TextAnimation.DefaultWobbleSpeed),
				Number(widget, actions, animation, "Delay",
					"Seconds between one letter's drift and the next one's. 0 moves them as one.",
					TextAnimation.PropertyName.WobbleDelay, 0, TextAnimation.MaxDelay, 0.01,
					TextAnimation.DefaultWobbleDelay),
				Number(widget, actions, animation, "Soft follow",
					"How fast letters ease towards where they should be. Lower is lazier; 0 is off.",
					TextAnimation.PropertyName.WobbleFollow, 0, TextAnimation.MaxFollow, 0.5, 0),
			]),
			ColourShift(widget, actions, animation, defaults),
			new ConfigGroup("Drawing", [
				Switch(widget, actions, animation, "Smooth letters",
					"Stops moving letters from jittering. Switch off if the font shows holes or streaks.",
					TextAnimation.PropertyName.Smooth, true),
			]),
		];
	}
}
