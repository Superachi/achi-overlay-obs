using System;
using Godot;

// The settings rows of one Motion, the same for entering and leaving. Any widget
// with a Motion can put them in a tab: the changes go through the edit history.
public static class MotionRows
{
	// Name is "enter" or "exit" in a tooltip's words, e.g. "comes in" / "goes away".
	public static WidgetProperty[] Create(OverlayWidget widget, WidgetActions actions,
		Motion motion, string sideLabel, bool withSound = true, string durationNote = "")
	{
		WidgetProperty[] sound = withSound
			? SoundRows.Create(motion.Sound, (property, value, scrolled) =>
				actions.SetSetting(widget, motion.Sound, property, value, scrolled))
			: [];

		return [
			Number(widget, actions, motion, "Duration", "How many seconds the motion takes." + durationNote,
				Motion.PropertyName.Duration, Motion.MinDuration, Motion.MaxDuration, 0.05,
				Motion.DefaultDuration),
			Toggle(widget, actions, motion, "Fade", "Fades between invisible and solid.",
				Motion.PropertyName.Fade),
			Toggle(widget, actions, motion, "Constant speed",
				"Moves at one speed all the way, instead of easing to a stop or away from it.",
				Motion.PropertyName.ConstantSpeed),
			new ChoiceProperty("Size", Enum.GetNames<SizeEffect>(), () => motion.Size,
				size => actions.SetSetting(widget, motion, Motion.PropertyName.Size, size),
				Reset: (int)SizeEffect.None)
			{
				Tooltip = "Grow: grows from nothing, or shrinks away. Bulge: overshoots its size " +
					"on the way in and then settles; on the way out it swells, then shrinks away.",
			},
			Number(widget, actions, motion, "Bulge amount",
				"How much bigger than normal it gets at most. 0.2 is a fifth bigger.",
				Motion.PropertyName.BulgeAmount, Motion.MinBulge, Motion.MaxBulge, 0.05,
				Motion.DefaultBulge) with { Shown = () => motion.Size == (int)SizeEffect.Bulge },
			new ChoiceProperty(sideLabel, Enum.GetNames<SlideSide>(), () => motion.SlideFrom,
				side => actions.SetSetting(widget, motion, Motion.PropertyName.SlideFrom, side),
				Reset: (int)SlideSide.None)
			{
				Tooltip = "The side it slides in from, or out to. None turns sliding off.",
			},
			Number(widget, actions, motion, "Slide distance",
				"How far it travels while sliding, in pixels.", Motion.PropertyName.SlideDistance,
				0, Motion.MaxSlideDistance, 1, Motion.DefaultSlideDistance),
			.. sound,
		];
	}

	private static NumberProperty Number(OverlayWidget widget, WidgetActions actions, Motion motion,
		string label, string tooltip, StringName property, double min, double max, double step,
		float reset)
	{
		return new NumberProperty(label, min, max, step, () => motion.Get(property).AsSingle(),
			(value, scrolled) => actions.SetSetting(widget, motion, property, (float)value, scrolled),
			Reset: reset, Preview: value => motion.Set(property, (float)value))
		{
			Tooltip = tooltip,
		};
	}

	private static ToggleProperty Toggle(OverlayWidget widget, WidgetActions actions, Motion motion,
		string label, string tooltip, StringName property)
	{
		return new ToggleProperty(label, () => motion.Get(property).AsBool(),
			on => actions.SetSetting(widget, motion, property, on), Reset: false)
		{
			Tooltip = tooltip,
		};
	}
}
