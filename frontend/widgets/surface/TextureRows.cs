using System;
using Godot;

// The settings rows of a TextureStyle, and of the mask and tint it takes from its
// surface's SurfaceStyle, for any widget that fills a Surface with an image.
public static class TextureRows
{
	// The image and how it fits, tiles and scrolls. mask makes it the rows of a mask image,
	// which a widget with a texture has next to its own: labelled so, and with Invert.
	public static WidgetProperty[] Image(OverlayWidget widget, WidgetActions actions,
		TextureStyle texture, bool mask = false)
	{
		// "Fit" alone, or "Mask fit" next to the texture's.
		string Name(string label) => mask ? $"Mask {label.ToLowerInvariant()}" : label;
		string what = mask ? "mask image" : "image";
		string whole = mask ? "The mask" : "The texture";

		NumberProperty Number(string label, string tooltip, StringName property, double min,
			double max, double step, float reset) =>
			new(Name(label), min, max, step, () => texture.Get(property).AsSingle(),
				(value, scrolled) => actions.SetSetting(widget, texture, property, (float)value, scrolled),
				Reset: reset, Preview: value => texture.Set(property, (float)value))
			{
				Tooltip = tooltip,
			};

		// Up to one image either way, once there is an image.
		NumberProperty Offset(string label, string tooltip, StringName property, Func<float> side) =>
			new(Name(label), -TextureStyle.MaxOffset, TextureStyle.MaxOffset, 1,
				() => texture.Get(property).AsSingle(),
				(value, scrolled) => actions.SetSetting(widget, texture, property, (float)value, scrolled),
				Reset: 0, Preview: value => texture.Set(property, (float)value))
			{
				Tooltip = tooltip,
				CurrentMax = () => side(),
				CurrentMin = () => -side(),
				Shown = () => side() > 0,
			};

		ToggleProperty Toggle(string label, string tooltip, StringName property) =>
			new(Name(label), () => texture.Get(property).AsBool(),
				on => actions.SetSetting(widget, texture, property, on), false)
			{
				Tooltip = tooltip,
			};

		return [
			new ImageFileProperty(mask ? "Mask image" : "Texture", () => texture.FileName,
				file => actions.SetSetting(widget, texture, TextureStyle.PropertyName.FileName, file))
			{
				Tooltip = mask
					? "An image that cuts the box into its shape: it shows where the image is opaque " +
						"(PNG, JPG, GIF, ICO or SVG; a GIF shows its first frame)."
					: "The image that fills the box (PNG, JPG, GIF, ICO or SVG). A GIF shows its first frame.",
			},
			.. (mask ? new WidgetProperty[] { Invert(widget, actions, texture) } : []),
			new ChoiceProperty(Name("Filtering"), ["Smooth", "Pixelated"], () => texture.Pixelated ? 1 : 0,
				choice => actions.SetSetting(widget, texture, TextureStyle.PropertyName.Pixelated, choice == 1),
				Reset: 0)
			{
				Tooltip = "How the image looks when scaled. Pixelated keeps pixel art sharp.",
			},
			new ChoiceProperty(Name("Fit"), ["Stretch", "Fill"], () => texture.Fit,
				choice => actions.SetSetting(widget, texture, TextureStyle.PropertyName.Fit, choice),
				Reset: TextureStyle.Fill)
			{
				Tooltip = "Stretch squeezes the image into the box. Fill covers the box, cropping the image " +
					"and keeping its proportions. Not used while tiling.",
				Shown = () => !texture.Tiling,
			},
			Toggle("Tile horizontally", "Repeats the image sideways.", TextureStyle.PropertyName.TileHorizontally),
			Toggle("Tile vertically", "Repeats the image up and down.", TextureStyle.PropertyName.TileVertically),
			Number(mask ? "Scale" : "Texture scale", $"How big the {what} is drawn, against its own size. Only while tiling.",
				TextureStyle.PropertyName.Scale, TextureStyle.MinScale, TextureStyle.MaxScale, 0.05, 1) with
			{
				Shown = () => texture.Tiling,
			},
			Offset("Offset X", "How far the image is moved sideways, in pixels of the image itself. " +
				"The most is its width.", TextureStyle.PropertyName.OffsetX, () => texture.ImageSize.X),
			Offset("Offset Y", "How far the image is moved up or down, in pixels of the image itself. " +
				"The most is its height.", TextureStyle.PropertyName.OffsetY, () => texture.ImageSize.Y),
			Number("Scroll speed", $"How fast {whole.ToLowerInvariant()} moves, in pixels per second. 0 holds it still. " +
				"On a side that doesn't tile, the image leaves the box and shows nothing there until it comes back.",
				TextureStyle.PropertyName.ScrollSpeed, 0, TextureStyle.MaxScrollSpeed, 1, 0),
			Number("Scroll direction", $"Which way {whole.ToLowerInvariant()} moves, in degrees. 0 is rightward, 90 is downward.",
				TextureStyle.PropertyName.ScrollDirection, 0, 359, 1, 0) with
			{
				Shown = () => texture.ScrollSpeed > 0,
			},
		];
	}

	private static ToggleProperty Invert(OverlayWidget widget, WidgetActions actions, TextureStyle texture)
	{
		return new ToggleProperty("Mask invert", () => texture.Invert,
			on => actions.SetSetting(widget, texture, TextureStyle.PropertyName.Invert, on), false)
		{
			Tooltip = "Swaps what the mask cuts: the box shows where the mask image is see-through instead.",
		};
	}

	// The gradient mask and the tint: the surface style's gradient and colours. The corners are
	// SurfaceRows.Create(..., part: SurfacePart.Corners).
	public static WidgetProperty[] Gradient(OverlayWidget widget, WidgetActions actions,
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
