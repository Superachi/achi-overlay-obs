using System;
using Godot;

// The texture input (issue #46): the row that takes an image, and a button that opens how it
// is drawn in a linked window. For any widget with an image: hold a TextureStyle, give it to
// a Surface and list these rows.
public static class TextureWindow
{
	// label names the image, such as "Texture" or "Mask image", and tooltip says what it is
	// for. mask adds the settings only a mask has. showing is told when the window opens
	// (true) and goes away (false), and fileChosen after an image is chosen.
	public static WidgetProperty[] Create(OverlayWidget widget, WidgetActions actions,
		TextureStyle texture, string label, string tooltip, bool mask = false,
		Action<bool> showing = null, Action fileChosen = null)
	{
		var window = new LinkedWindow($"{WidgetTitle.Of(widget.Name)} - {label}", () =>
		{
			// There is no text area among the rows to be told about.
			var page = new ConfigPage(new ConfigTab(label, TextureRows.Settings(widget, actions, texture, mask)),
				_ => { })
			{
				Visible = true,
			};
			page.AddChild(new TextureMeasure(texture));
			if (showing != null)
			{
				page.TreeEntered += () => showing(true);
				page.TreeExiting += () => showing(false);
			}

			return page;
		});

		return [
			TextureRows.File(widget, actions, texture, label, tooltip, fileChosen),
			new LinkedProperty($"{label} settings", window)
			{
				Tooltip = "How the image is drawn: filtering, turning, animation, 9-slice, fit, tiling and scrolling.",
			},
		];
	}
}
