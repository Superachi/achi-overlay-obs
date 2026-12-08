using Godot;

// Rows for the chat's settings which more than one place uses.
public static class ChatRows
{
	// With a slider, so only for what is safe to preview.
	public static NumberProperty Number(OverlayWidget widget, WidgetActions actions,
		GodotObject settings, string label, string tooltip, StringName property, double min,
		double max, double step, float reset)
	{
		return new NumberProperty(label, min, max, step,
			() => settings.Get(property).AsSingle(),
			(value, scrolled) => actions.SetSetting(widget, settings, property, (float)value, scrolled),
			Reset: reset, Preview: value => settings.Set(property, (float)value))
		{
			Tooltip = tooltip,
		};
	}

	// A number from 0 to 1, such as a transparency.
	public static NumberProperty Fraction(ChatWidget widget, WidgetActions actions,
		string label, string tooltip, StringName property, float reset)
	{
		return Number(widget, actions, widget.Style, label, tooltip, property, 0, 1, 0.01, reset);
	}

	public static ColorProperty Colour(ChatWidget widget, WidgetActions actions,
		string tooltip, StringName property, Color reset)
	{
		ChatStyle style = widget.Style;
		return new ColorProperty("Colour", () => style.Get(property).AsColor(),
			value => actions.SetSetting(widget, style, property, value),
			value => style.Set(property, value), reset)
		{
			Tooltip = tooltip,
		};
	}

	public static ToggleProperty Toggle(ChatWidget widget, WidgetActions actions,
		string label, string tooltip, StringName property, bool reset)
	{
		ChatStyle style = widget.Style;
		return new ToggleProperty(label, () => style.Get(property).AsBool(),
			on => actions.SetSetting(widget, style, property, on), reset)
		{
			Tooltip = tooltip,
		};
	}
}
