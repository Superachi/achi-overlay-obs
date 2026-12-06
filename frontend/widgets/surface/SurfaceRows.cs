using Godot;

// The settings rows of a SurfaceStyle, for any widget that holds one. The prefix goes
// in front of each label, such as "Box " when a widget has more than one surface.
// part gives just the fill rows or just the corner rows, for RectangleRows.
public static class SurfaceRows
{
	public static WidgetProperty[] Create(OverlayWidget widget, WidgetActions actions,
		SurfaceStyle style, string prefix = "", SurfaceStyle defaults = null,
		SurfacePart part = SurfacePart.All)
	{
		// What reset gives, for a widget whose surface starts out differently.
		defaults ??= new SurfaceStyle();

		NumberProperty Number(string label, string tooltip, StringName property, double max,
			double step, float reset) =>
			new(prefix + label, 0, max, step, () => style.Get(property).AsSingle(),
				(value, scrolled) => actions.SetSetting(widget, style, property, (float)value, scrolled),
				Reset: reset, Preview: value => style.Set(property, (float)value))
			{
				Tooltip = tooltip,
			};

		NumberProperty Radius(string label, string tooltip, StringName property) =>
			Number(label, tooltip, property, SurfaceStyle.MaxRadius, 1, 0) with
			{
				Shown = () => style.SeparateCorners,
			};

		ToggleProperty Toggle(string label, string tooltip, StringName property, bool reset) =>
			new(prefix + label, () => style.Get(property).AsBool(),
				on => actions.SetSetting(widget, style, property, on), reset)
			{
				Tooltip = tooltip,
			};

		ColorProperty Colour(string label, string tooltip, StringName property, Color reset) =>
			new(prefix + label, () => style.Get(property).AsColor(),
				value => actions.SetSetting(widget, style, property, value),
				value => style.Set(property, value), reset)
			{
				Tooltip = tooltip,
			};

		WidgetProperty[] fill = [
			new ChoiceProperty(prefix + "Style", ["Filled", "Outline"],
				() => style.Outline ? 1 : 0,
				choice => actions.SetSetting(widget, style, SurfaceStyle.PropertyName.Outline, choice == 1),
				Reset: defaults.Outline ? 1 : 0)
			{
				Tooltip = "Filled colours the whole box. Outline only draws a border.",
			},
			Number("Outline width", "How thick the border is, in pixels. It grows inward.",
				SurfaceStyle.PropertyName.OutlineWidth, SurfaceStyle.MaxOutlineWidth, 1, defaults.OutlineWidth) with
			{
				Shown = () => style.Outline,
			},
			Colour("Colour", "The colour of the box, or where the gradient starts.",
				SurfaceStyle.PropertyName.Color, defaults.Color),
			Number("Colour transparency", "How see-through the colour is. 0 is solid, 1 is invisible.",
				SurfaceStyle.PropertyName.StartTransparency, 1, 0.01, defaults.StartTransparency) with
			{
				Shown = () => !style.Gradient,
			},
			Toggle("Gradient", "Fades the colour into a second colour across the box.",
				SurfaceStyle.PropertyName.Gradient, defaults.Gradient),
			Number("Start transparency", "How see-through the box is where the gradient starts.",
				SurfaceStyle.PropertyName.StartTransparency, 1, 0.01, defaults.StartTransparency) with
			{
				Shown = () => style.Gradient,
			},
			Colour("End colour", "The colour the gradient ends in.",
				SurfaceStyle.PropertyName.EndColor, defaults.EndColor) with
			{
				Shown = () => style.Gradient,
			},
			Number("End transparency", "How see-through the box is where the gradient ends. 1 fades it out.",
				SurfaceStyle.PropertyName.EndTransparency, 1, 0.01, defaults.EndTransparency) with
			{
				Shown = () => style.Gradient,
			},
			Number("Direction", "Which way the gradient runs, in degrees. 0 is left to right, 90 is top to bottom.",
				SurfaceStyle.PropertyName.Direction, 359, 1, defaults.Direction) with
			{
				Shown = () => style.Gradient,
			},
		];

		WidgetProperty[] corners = [
			Number("Corner radius", "How round the corners are, in pixels. The most is half the shortest side.",
				SurfaceStyle.PropertyName.Radius, SurfaceStyle.MaxRadius, 1, defaults.Radius) with
			{
				Shown = () => !style.SeparateCorners,
			},
			Toggle("Separate corners", "Gives each corner a radius of its own.",
				SurfaceStyle.PropertyName.SeparateCorners, defaults.SeparateCorners),
			Radius("Top left radius", "How round the top left corner is, in pixels.",
				SurfaceStyle.PropertyName.TopLeft),
			Radius("Top right radius", "How round the top right corner is, in pixels.",
				SurfaceStyle.PropertyName.TopRight),
			Radius("Bottom right radius", "How round the bottom right corner is, in pixels.",
				SurfaceStyle.PropertyName.BottomRight),
			Radius("Bottom left radius", "How round the bottom left corner is, in pixels.",
				SurfaceStyle.PropertyName.BottomLeft),
		];

		return part switch
		{
			SurfacePart.Fill => fill,
			SurfacePart.Corners => corners,
			_ => [.. fill, .. corners],
		};
	}
}

// Which rows of a SurfaceStyle to make.
public enum SurfacePart { All, Fill, Corners }
