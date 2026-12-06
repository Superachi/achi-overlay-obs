using Godot;

// The settings rows of a TextureStyle, and of the mask and tint it takes from its
// surface's SurfaceStyle, for any widget that fills a Surface with an image.
public static class TextureRows
{
	// The image and how it fits, tiles and scrolls.
	public static WidgetProperty[] Image(OverlayWidget widget, WidgetActions actions, TextureStyle texture)
	{
		NumberProperty Number(string label, string tooltip, StringName property, double min,
			double max, double step, float reset) =>
			new(label, min, max, step, () => texture.Get(property).AsSingle(),
				(value, scrolled) => actions.SetSetting(widget, texture, property, (float)value, scrolled),
				Reset: reset, Preview: value => texture.Set(property, (float)value))
			{
				Tooltip = tooltip,
			};

		ToggleProperty Toggle(string label, string tooltip, StringName property) =>
			new(label, () => texture.Get(property).AsBool(),
				on => actions.SetSetting(widget, texture, property, on), false)
			{
				Tooltip = tooltip,
			};

		return [
			new ImageFileProperty("Texture", () => texture.FileName,
				file => actions.SetSetting(widget, texture, TextureStyle.PropertyName.FileName, file))
			{
				Tooltip = "The image that fills the box (PNG, JPG, GIF, ICO or SVG). A GIF shows its first frame.",
			},
			new ChoiceProperty("Filtering", ["Smooth", "Pixelated"], () => texture.Pixelated ? 1 : 0,
				choice => actions.SetSetting(widget, texture, TextureStyle.PropertyName.Pixelated, choice == 1),
				Reset: 0)
			{
				Tooltip = "How the image looks when scaled. Pixelated keeps pixel art sharp.",
			},
			new ChoiceProperty("Fit", ["Stretch", "Fill"], () => texture.Fit,
				choice => actions.SetSetting(widget, texture, TextureStyle.PropertyName.Fit, choice),
				Reset: TextureStyle.Fill)
			{
				Tooltip = "Stretch squeezes the image into the box. Fill covers the box, cropping the image " +
					"and keeping its proportions. Not used while tiling.",
				Shown = () => !texture.Tiling,
			},
			Toggle("Tile horizontally", "Repeats the image sideways.", TextureStyle.PropertyName.TileHorizontally),
			Toggle("Tile vertically", "Repeats the image up and down.", TextureStyle.PropertyName.TileVertically),
			Number("Texture scale", "How big the image is drawn, against its own size. Only while tiling.",
				TextureStyle.PropertyName.Scale, TextureStyle.MinScale, TextureStyle.MaxScale, 0.05, 1) with
			{
				Shown = () => texture.Tiling,
			},
			Number("Scroll speed", "How fast the texture moves, in pixels per second. 0 holds it still. " +
				"On a side that doesn't tile, the image leaves the box and shows nothing there until it comes back.",
				TextureStyle.PropertyName.ScrollSpeed, 0, TextureStyle.MaxScrollSpeed, 1, 0),
			Number("Scroll direction", "Which way the texture moves, in degrees. 0 is rightward, 90 is downward.",
				TextureStyle.PropertyName.ScrollDirection, 0, 359, 1, 0) with
			{
				Shown = () => texture.ScrollSpeed > 0,
			},
		];
	}

	// The gradient mask and the tint: the surface style's gradient and colours. The corners are
	// SurfaceRows.Create(..., cornersOnly: true).
	public static WidgetProperty[] Mask(OverlayWidget widget, WidgetActions actions,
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
