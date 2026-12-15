using System;
using Godot;

// The texture input (issue #46): a switch for using the image at all, and while it is on the
// row that takes it and a button that opens how it is drawn in a linked window. For any widget with an image: hold a TextureStyle, give it to
// a Surface and list these rows.
public static class TextureWindow
{
	// label names the image, such as "Texture" or "Mask image", and tooltip says what it is
	// for. mask adds the settings only a mask has. boxFor sizes the box with a new image, as
	// in TextureRows.File.
	public static WidgetProperty[] Create(OverlayWidget widget, WidgetActions actions,
		TextureStyle texture, string label, string tooltip, bool mask = false,
		Func<string, Vector2?> boxFor = null, bool switchable = true)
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
			page.TreeEntered += () => texture.SettingsOpen++;
			page.TreeExiting += () => texture.SettingsOpen--;

			return page;
		});

		// A picture that can't be switched off is always there.
		Func<bool> shown = () => !switchable || texture.Enabled;
		return [
			.. switchable
				? new WidgetProperty[]
				{
					new ToggleProperty($"Use {label.ToLower()}", () => texture.Enabled,
						on => actions.SetSetting(widget, texture, TextureStyle.PropertyName.Enabled, on), true)
					{
						Tooltip = "Off leaves the image out, and keeps it and its settings for later.",
					},
				}
				: [],
			TextureRows.File(widget, actions, texture, label, tooltip, boxFor) with { Shown = shown },
			new LinkedProperty($"{label} settings", window)
			{
				Tooltip = "How the image is drawn: filtering, blur, turning, animation, 9-slice, fit, tiling and scrolling.",
				Shown = shown,
			},
		];
	}
}
