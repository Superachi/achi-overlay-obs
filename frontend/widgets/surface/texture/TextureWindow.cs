using System;
using Godot;

// The texture input (issue #46): the row that takes an image, and a button that opens how it
// is drawn in a linked window. For any widget with an image: hold a TextureStyle, give it to
// a Surface and list these rows.
public static class TextureWindow
{
	// label names the image, such as "Texture" or "Mask image", and tooltip says what it is
	// for. mask adds the settings only a mask has.
	public static WidgetProperty[] Create(OverlayWidget widget, WidgetActions actions,
		TextureStyle texture, string label, string tooltip, bool mask = false)
	{
		var window = new LinkedWindow($"{WidgetTitle.Of(widget.Name)} - {label}", () =>
			// There is no text area among the rows to be told about.
			new ConfigPage(new ConfigTab(label, TextureRows.Settings(widget, actions, texture, mask)), _ => { })
			{
				Visible = true,
			});

		return [
			TextureRows.File(widget, actions, texture, label, tooltip),
			new LinkedProperty($"{label} settings", window)
			{
				Tooltip = "How the image is drawn: filtering, fit, tiling, offset, scrolling and more.",
			},
		];
	}
}
