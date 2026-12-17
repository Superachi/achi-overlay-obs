using System;
using System.Linq;
using Godot;

// The pages of the PNGTuber widget's config menu: its pictures, the voice, the motions, the
// blink and the transitions (issue #102).
public static class PngTuberTabs
{
	public static ConfigTab[] Create(PngTuberWidget widget, WidgetActions actions)
	{
		return [
			new ConfigTab("Images", Images(widget, actions), "The picture while quiet and while speaking"),
			new ConfigTab("Voice", Voice(widget, actions), "When you count as speaking"),
			new ConfigTab("Motion", Motion(widget, actions), "How the picture moves with your voice"),
			new ConfigTab("Blink", Blink(widget, actions), "Eyes that close now and then"),
			new ConfigTab("Transition", Transition(widget, actions), "The motion as you start and stop speaking"),
			new ConfigTab("Widget", [new ConfigGroup(null, widget.Properties(actions))],
				"The widget itself"),
		];
	}

	private static ConfigGroup[] Images(PngTuberWidget widget, WidgetActions actions)
	{
		return [
			new ConfigGroup("Idle", TextureWindow.Create(widget, actions, widget.Idle, "Idle",
				"The picture while you are quiet (PNG, JPG, GIF, ICO or SVG). Drop one on the widget too.",
				boxFor: widget.BoxFor, switchable: false)),
			new ConfigGroup("Speaking", TextureWindow.Create(widget, actions, widget.Speaking, "Speaking",
				"The picture while you speak. Without one, the idle picture stays.",
				boxFor: widget.BoxFor, switchable: false)),
		];
	}

	private static ConfigGroup[] Voice(PngTuberWidget widget, WidgetActions actions)
	{
		PngTuberStyle style = widget.Style;
		return [
			new ConfigGroup(null, [
				new MeterProperty("Level", () => style.ThresholdDb, () => widget.IsDrawn)
				{
					Tooltip = "The microphone's level now, with a line at the threshold. Pick the " +
						"microphone in the top bar.",
				},
				Number(widget, actions, "Threshold",
					"How loud you must be, in dB, to count as speaking. Higher needs a louder voice.",
					PngTuberStyle.PropertyName.ThresholdDb, AudioLevel.Floor, 0, 1,
					PngTuberStyle.DefaultThresholdDb),
				Number(widget, actions, "Attack",
					"How quickly the level rises, in milliseconds. 0 follows every sound at once.",
					PngTuberStyle.PropertyName.AttackMs, 0, PngTuberStyle.MaxAttackMs, 5,
					PngTuberStyle.DefaultAttackMs),
				Number(widget, actions, "Release",
					"How slowly the level falls, in milliseconds. Higher keeps the speaking picture a " +
						"moment after you stop, so it doesn't flip between words.",
					PngTuberStyle.PropertyName.ReleaseMs, 0, PngTuberStyle.MaxReleaseMs, 10,
					PngTuberStyle.DefaultReleaseMs),
				Number(widget, actions, "Full motion at",
					"The level in dB that gives the motions their full strength. Motion grows from the " +
						"threshold up to here.",
					PngTuberStyle.PropertyName.FullMotionDb, AudioLevel.Floor, 0, 1,
					PngTuberStyle.DefaultFullDb),
			]),
		];
	}

	private static ConfigGroup[] Motion(PngTuberWidget widget, WidgetActions actions)
	{
		PngTuberStyle style = widget.Style;
		Func<bool> custom = () => style.Pivot == PngTuberStyle.Custom;
		return [
			new ConfigGroup("Voice motion", [
				Strength(widget, actions, "Hop",
					"How high the picture jumps on a sound. 0 is off, 1 is the usual size.",
					PngTuberStyle.PropertyName.Hop),
				Number(widget, actions, "Bounciness",
					"How much a hop bounces on landing. 0 lands flat, 1 bounces a few times.",
					PngTuberStyle.PropertyName.Bounciness, 0, 1, 0.05, PngTuberStyle.DefaultBounciness)
					with { Shown = () => style.Hop > 0 },
				Strength(widget, actions, "Wiggle",
					"How far the picture rocks left and right while you speak. 0 is off.",
					PngTuberStyle.PropertyName.Wiggle),
				Strength(widget, actions, "Squash and stretch",
					"How much the picture gets taller and thinner on a loud sound, and shorter and " +
						"wider as it settles. 0 is off.", PngTuberStyle.PropertyName.Squash),
				Strength(widget, actions, "Shake",
					"A small, fast jitter while you speak. 0 is off.", PngTuberStyle.PropertyName.Shake),
				new ChoiceProperty("Motion size", ["Follows volume", "Fixed"], () => style.MotionSize,
					choice => actions.SetSetting(widget, style, PngTuberStyle.PropertyName.MotionSize, choice),
					Reset: PngTuberStyle.FollowsVolume)
				{
					Tooltip = "Follows volume: quiet speech moves less. Fixed: the same size at any " +
						"volume while speaking.",
				},
			]),
			new ConfigGroup("Pivot", [
				new ChoiceProperty("Pivot", ["Bottom middle", "Center", "Custom"], () => style.Pivot,
					choice => actions.SetSetting(widget, style, PngTuberStyle.PropertyName.Pivot, choice),
					Reset: PngTuberStyle.BottomMiddle)
				{
					Tooltip = "Where wiggle, squash and stretch, sway and the transitions turn and scale " +
						"around. Hop and shake just move the picture.",
				},
				Number(widget, actions, "Pivot X",
					"Sideways, in % of the box. 0 is the left edge, 100 the right.",
					PngTuberStyle.PropertyName.PivotX, -100, 200, 1, PngTuberStyle.DefaultPivotX)
					with { Shown = custom },
				Number(widget, actions, "Pivot Y",
					"Up and down, in % of the box. 0 is the top edge, 100 the bottom.",
					PngTuberStyle.PropertyName.PivotY, -100, 200, 1, PngTuberStyle.DefaultPivotY)
					with { Shown = custom },
			]),
			new ConfigGroup("Sway", [
				Strength(widget, actions, "Sway",
					"A slow, gentle movement that runs all the time, also while quiet, for a breathing " +
						"look. 0 is off.", PngTuberStyle.PropertyName.Sway),
				Number(widget, actions, "Sway speed", "How fast it sways. 1 is slow and calm.",
					PngTuberStyle.PropertyName.SwaySpeed, 0.1, PngTuberStyle.MaxSwaySpeed, 0.1,
					PngTuberStyle.DefaultSwaySpeed) with { Shown = () => style.Sway > 0 },
			]),
		];
	}

	private static ConfigGroup[] Blink(PngTuberWidget widget, WidgetActions actions)
	{
		PngTuberStyle style = widget.Style;
		return [
			new ConfigGroup(null, [
				new ToggleProperty("Blink", () => style.Blink,
					value => actions.SetSetting(widget, style, PngTuberStyle.PropertyName.Blink, value),
					Reset: false)
				{
					Tooltip = "Draws an eyes picture on top, open most of the time and closed for a " +
						"moment now and then.",
				},
				.. WhileBlinking(style, [
					.. TextureWindow.Create(widget, actions, widget.Eyes, "Eyes",
						"A picture of exactly 2 frames, as a 2-frame GIF or sprite sheet: open eyes, " +
						"then closed. Its art should cover any eyes in the other pictures.",
						switchable: false),
					new RangeProperty("Interval", 0.1, PngTuberStyle.MaxBlinkWait, 0.1,
						() => new Vector2(style.BlinkMin, style.BlinkMax),
						(value, _) => SetInterval(widget, actions, value),
						value => (style.BlinkMin, style.BlinkMax) = (value.X, value.Y),
						new Vector2(PngTuberStyle.DefaultBlinkMin, PngTuberStyle.DefaultBlinkMax))
					{
						Tooltip = "Seconds between blinks: each wait is a random time between the two.",
					},
					Number(widget, actions, "Duration", "How long the eyes stay closed, in milliseconds.",
						PngTuberStyle.PropertyName.BlinkMs, 20, PngTuberStyle.MaxBlinkMs, 10,
						PngTuberStyle.DefaultBlinkMs),
				]),
			]),
		];
	}

	// Rows that only show while Blink is on.
	private static WidgetProperty[] WhileBlinking(PngTuberStyle style, WidgetProperty[] rows)
	{
		return [.. rows.Select(row => row with
		{
			Shown = () => style.Blink && row.Shown?.Invoke() != false,
		})];
	}

	private static ConfigGroup[] Transition(PngTuberWidget widget, WidgetActions actions)
	{
		return [
			new ConfigGroup("Starting to speak", AccentRows.Create(widget, actions, widget.StartAccent,
				"Motion")),
			new ConfigGroup("Stopping", AccentRows.Create(widget, actions, widget.StopAccent, "Motion")),
		];
	}

	private static void SetInterval(PngTuberWidget widget, WidgetActions actions, Vector2 value)
	{
		actions.SetSettings(widget, widget.Style, [
			(PngTuberStyle.PropertyName.BlinkMin, value.X),
			(PngTuberStyle.PropertyName.BlinkMax, value.Y),
		]);
	}

	private static NumberProperty Strength(PngTuberWidget widget, WidgetActions actions, string label,
		string tooltip, StringName property)
	{
		return Number(widget, actions, label, tooltip, property, 0, PngTuberStyle.MaxStrength, 0.05, 0);
	}

	private static NumberProperty Number(PngTuberWidget widget, WidgetActions actions, string label,
		string tooltip, StringName property, double min, double max, double step, float reset)
	{
		return ChatRows.Number(widget, actions, widget.Style, label, tooltip, property, min, max, step,
			reset);
	}
}
