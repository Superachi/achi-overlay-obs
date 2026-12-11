using System;
using Godot;

// The pages of the alert box's config menu.
public static class AlertTabs
{
	public static ConfigTab[] Create(AlertWidget widget, WidgetActions actions)
	{
		return [
			new ConfigTab("Alert", Alert(widget, actions), "How long an alert stays, and a test"),
			new ConfigTab("Image", Image(widget, actions), "The picture"),
			new ConfigTab("Text", Text(widget, actions), "The words and how they look"),
			new ConfigTab("Widget", [new ConfigGroup(null, widget.Properties(actions))],
				"The widget itself"),
		];
	}

	private static ConfigGroup[] Alert(AlertWidget widget, WidgetActions actions)
	{
		return [
			new ConfigGroup(null, [
				Number(widget, actions, "Duration",
					"Seconds an alert stays, not counting how it comes in and leaves.",
					AlertSettings.PropertyName.Duration, AlertSettings.MinDuration,
					AlertSettings.MaxDuration, 0.5, AlertSettings.DefaultDuration),
				SoundRow.Create(widget, actions, "Alert sound", "Played as an alert starts.",
					widget.Settings.Sound),
				new ButtonProperty("Test alert", () => widget.Show(new AlertContent(widget.Settings.Text)))
				{
					Tooltip = "Shows the alert once, as it looks on stream.",
				},
			]),
		];
	}

	private static ConfigGroup[] Image(AlertWidget widget, WidgetActions actions)
	{
		AlertSettings settings = widget.Settings;
		return [
			new ConfigGroup(null, [
				new ImageFileProperty("Image", () => settings.ImageFile,
					file => actions.SetSetting(widget, settings, AlertSettings.PropertyName.ImageFile, file))
				{
					Tooltip = "The picture (PNG, JPG, GIF, ICO or SVG). A GIF animates.",
				},
				new NumberProperty("Image size", AlertSettings.MinImageSize, AlertSettings.MaxImageSize, 1,
					() => settings.ImageSize,
					(value, scrolled) => actions.SetSetting(widget, settings,
						AlertSettings.PropertyName.ImageSize, (int)value, scrolled),
					Reset: AlertSettings.DefaultImageSize,
					Preview: value => settings.ImageSize = (int)value)
				{
					Tooltip = "How big the picture is, in pixels along its longest side.",
				},
				new ChoiceProperty("Image position", Enum.GetNames<IconSide>(), () => settings.ImagePosition,
					side => actions.SetSetting(widget, settings, AlertSettings.PropertyName.ImagePosition, side),
					Reset: (int)IconSide.Above)
				{
					Tooltip = "Where the picture is, compared to the text.",
				},
			]),
			.. Motions(widget, actions, settings.ImageEnter, settings.ImageExit),
		];
	}

	private static ConfigGroup[] Motions(AlertWidget widget, WidgetActions actions, Motion enter,
		Motion exit)
	{
		return [
			new ConfigGroup("Enter", MotionRows.Create(widget, actions, enter, "Slide in from")),
			new ConfigGroup("Exit", MotionRows.Create(widget, actions, exit, "Slide out to")),
		];
	}

	private static ConfigGroup[] Text(AlertWidget widget, WidgetActions actions)
	{
		AlertSettings settings = widget.Settings;
		return [
			new ConfigGroup(null, [
				new TextProperty("Text", () => settings.Text,
					text => actions.SetSetting(widget, settings, AlertSettings.PropertyName.Text, text),
					Multiline: true)
				{
					Tooltip = "What the alert says. Press Enter for more lines.",
				},
				TextAnimationWindow.Create(widget, actions, settings.Letters, "Letter animations",
					"Letters that hop, wiggle, bulge and more while the alert shows."),
			]),
			new ConfigGroup("Font", TextStyleRows.Create(widget.Style, (property, value, scrolled) =>
				actions.SetSetting(widget, widget.Style, property, value, scrolled))),
			.. Motions(widget, actions, settings.TextEnter, settings.TextExit),
		];
	}

	private static NumberProperty Number(AlertWidget widget, WidgetActions actions, string label,
		string tooltip, StringName property, double min, double max, double step, float reset)
	{
		AlertSettings settings = widget.Settings;
		return new NumberProperty(label, min, max, step, () => settings.Get(property).AsSingle(),
			(value, scrolled) => actions.SetSetting(widget, settings, property, (float)value, scrolled),
			Reset: reset, Preview: value => settings.Set(property, (float)value))
		{
			Tooltip = tooltip,
		};
	}
}
