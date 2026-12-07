using System;
using System.Linq;
using Godot;

// The settings of a RectangleStyle, for any widget that holds one (issue #43), as tabs:
//   Fill        Colour or Texture, and the rows of the one that is on
//   Mask image  the image that cuts the box
//   Look        the corners, and whatever the widget adds, such as its transparency
// The widget lists them as its own tabs, or RectangleWindow in a window of their own.
public static class RectangleRows
{
	// defaults is what reset gives, for a widget whose rectangle starts out differently.
	// extras go first in the Look tab, textureExtras after the texture's rows.
	// textureChosen is told the previous file name after a texture is chosen.
	public static ConfigTab[] Tabs(OverlayWidget widget, WidgetActions actions, RectangleStyle style,
		RectangleStyle defaults = null, WidgetProperty[] extras = null,
		WidgetProperty[] textureExtras = null, Action<string> textureChosen = null)
	{
		defaults ??= new RectangleStyle();
		bool textured() => style.Textured;
		bool coloured() => !style.Textured;

		var fill = new ChoiceProperty("Fill", ["Colour", "Texture"], () => style.Fill,
			choice => actions.SetSetting(widget, style, RectangleStyle.PropertyName.Fill, choice),
			Reset: defaults.Fill)
		{
			Tooltip = "A plain colour, or an image. Each keeps its own settings while the other is on.",
		};

		return [
			new ConfigTab("Fill", [
				new ConfigGroup(null, [fill]),
				new ConfigGroup("Colour", When(coloured,
					SurfaceRows.Create(widget, actions, style.Colours, defaults: defaults.Colours,
						part: SurfacePart.Fill))),
				new ConfigGroup("Texture", When(textured, [
					.. TextureWindow.Create(widget, actions, style.Picture, "Texture",
						"The image that fills the box (PNG, JPG, GIF, ICO or SVG).",
						fileChosen: textureChosen),
					.. textureExtras ?? [],
				])),
				new ConfigGroup("Gradient mask and tint", When(() => textured() && style.Picture.Enabled,
					TintRows.Create(widget, actions, style.Picture, style.Tint, defaults.Tint))),
			], "What fills the box"),
			new ConfigTab("Mask image", [
				new ConfigGroup(null, TextureWindow.Create(widget, actions, style.Mask, "Mask image",
					"An image that cuts the box into its shape: it shows where the image is opaque " +
					"(PNG, JPG, GIF, ICO or SVG).", mask: true)),
			], "An image that cuts the box into its shape"),
			new ConfigTab("Look", [
				.. (extras is { Length: > 0 } ? new[] { new ConfigGroup(null, extras) } : []),
				new ConfigGroup("Corners", SurfaceRows.Create(widget, actions, style.Colours,
					defaults: defaults.Colours, part: SurfacePart.Corners)),
			], "Corners and see-through"),
		];
	}

	// The rows, shown only while the condition holds.
	private static WidgetProperty[] When(Func<bool> condition, WidgetProperty[] rows)
	{
		return [.. rows.Select(row => row with
		{
			Shown = () => condition() && row.Shown?.Invoke() != false,
		})];
	}
}
