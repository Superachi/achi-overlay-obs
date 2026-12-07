using Godot;

// The settings of the gradient mask and tint over a Surface's picture: its SurfaceStyle's
// gradient and colours. The corners are SurfaceRows.Create(..., part: SurfacePart.Corners).
public static class TintRows
{
	public static WidgetProperty[] Create(OverlayWidget widget, WidgetActions actions,
		TextureStyle texture, SurfaceStyle style, SurfaceStyle defaults)
	{
		NumberProperty Number(string label, string tooltip, StringName property, double max,
			double step, float reset) =>
			new(label, 0, max, step, () => style.Get(property).AsSingle(),
				(value, scrolled) => actions.SetSetting(widget, style, property, (float)value, scrolled),
				Reset: reset, Preview: value => style.Set(property, (float)value))
			{
				Tooltip = tooltip,
			};

		ColorProperty Colour(string label, string tooltip, StringName property, Color reset) =>
			new(label, () => style.Get(property).AsColor(),
				value => actions.SetSetting(widget, style, property, value),
				value => style.Set(property, value), reset)
			{
				Tooltip = tooltip,
			};

		return [
			new ToggleProperty("Gradient mask", () => style.Gradient,
				on => actions.SetSetting(widget, style, SurfaceStyle.PropertyName.Gradient, on), false)
			{
				Tooltip = "Fades the texture across the box. The mask stays still while the texture scrolls.",
			},
			Number("Start transparency", "How see-through the texture is where the mask starts.",
				SurfaceStyle.PropertyName.StartTransparency, 1, 0.01, defaults.StartTransparency) with
			{
				Shown = () => style.Gradient,
			},
			Number("End transparency", "How see-through the texture is where the mask ends. 1 fades it out.",
				SurfaceStyle.PropertyName.EndTransparency, 1, 0.01, defaults.EndTransparency) with
			{
				Shown = () => style.Gradient,
			},
			Number("Mask direction", "Which way the mask runs, in degrees. 0 is left to right, 90 is top to bottom.",
				SurfaceStyle.PropertyName.Direction, 359, 1, defaults.Direction) with
			{
				Shown = () => style.Gradient,
			},
			new ToggleProperty("Tint", () => texture.Tint,
				on => actions.SetSetting(widget, texture, TextureStyle.PropertyName.Tint, on), false)
			{
				Tooltip = "Colours the texture. White leaves it as it is.",
			},
			Colour("Tint colour", "The colour the texture is multiplied with, or where the mask starts.",
				SurfaceStyle.PropertyName.Color, defaults.Color) with
			{
				Shown = () => texture.Tint,
			},
			Colour("End tint colour", "The colour of the tint where the mask ends.",
				SurfaceStyle.PropertyName.EndColor, defaults.EndColor) with
			{
				Shown = () => texture.Tint && style.Gradient,
			},
		];
	}
}
