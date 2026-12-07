using System;
using System.Linq;
using Godot;

// The settings of a TextureStyle: the file, and how it is drawn. TextureWindow puts them
// together for any widget with an image (issue #46).
public static class TextureRows
{
	// The image itself. boxFor is asked, before an image is set, which size the widget's box
	// should take with it: null keeps the box.
	public static ImageFileProperty File(OverlayWidget widget, WidgetActions actions,
		TextureStyle texture, string label, string tooltip, Func<string, Vector2?> boxFor = null)
	{
		return new ImageFileProperty(label, () => texture.FileName,
			file => SetFile(widget, actions, texture, file, file == "" ? null : boxFor?.Invoke(file)))
		{
			Tooltip = tooltip,
		};
	}

	// Chooses another image, as one undo step, along with a new box size if one is given.
	// The cutting belonged to the old one, so it starts over: the whole image, all cells.
	public static void SetFile(OverlayWidget widget, WidgetActions actions, TextureStyle texture,
		string fileName, Vector2? box = null)
	{
		// The file last, so it is loaded with the new cutting.
		actions.SetSettings(widget, texture.Sheet, [
			(SpriteSheet.PropertyName.CellWidth, 0),
			(SpriteSheet.PropertyName.CellHeight, 0),
			(SpriteSheet.PropertyName.Frames, 0),
			(SpriteSheet.PropertyName.FileName, fileName),
		], box);
	}

	// How a sprite sheet is cut and plays, or how fast a GIF does. Other files have neither.
	private static WidgetProperty[] Animation(OverlayWidget widget, WidgetActions actions,
		SpriteSheet sheet)
	{
		return [.. SpriteSheetRows.Animation(sheet,
				(property, value, scrolled) => actions.SetSetting(widget, sheet, property, value, scrolled))
			.Select(row => row with
			{
				Shown = () => (sheet.IsPng || sheet.IsGif) && row.Shown?.Invoke() != false,
			})];
	}

	// Everything but the file, in groups. mask adds Invert, which only a mask image has.
	public static ConfigGroup[] Settings(OverlayWidget widget, WidgetActions actions,
		TextureStyle texture, bool mask)
	{
		return [
			new ConfigGroup(null, [
				.. (mask ? new WidgetProperty[] { Invert(widget, actions, texture) } : []),
				new ChoiceProperty("Filtering", ["Smooth", "Pixelated"], () => texture.Pixelated ? 1 : 0,
					choice => actions.SetSetting(widget, texture, TextureStyle.PropertyName.Pixelated, choice == 1),
					Reset: 0)
				{
					Tooltip = "How the image looks when scaled. Pixelated keeps pixel art sharp, unless blurred.",
				},
				new NumberProperty("Blur", 0, TextureStyle.MaxBlur, 1, () => texture.Blur,
					(value, scrolled) => actions.SetSetting(widget, texture, TextureStyle.PropertyName.Blur,
						(float)value, scrolled),
					Reset: 0, Preview: value => texture.Blur = (float)value)
				{
					Tooltip = "Makes the image hazy. 0 is sharp.",
				},
				new ChoiceProperty("Rotation", ["0°", "90°", "180°", "270°"], () => texture.Rotation / 90,
					choice => actions.SetSetting(widget, texture, TextureStyle.PropertyName.Rotation, choice * 90),
					Reset: 0)
				{
					Tooltip = "Turns the image clockwise. The box, offset and scrolling stay as they are.",
				},
				new ToggleProperty("Flip horizontally", () => texture.FlipHorizontally,
					on => actions.SetSetting(widget, texture, TextureStyle.PropertyName.FlipHorizontally, on), false)
				{
					Tooltip = "Mirrors the image left to right, after turning it.",
				},
				new ToggleProperty("Flip vertically", () => texture.FlipVertically,
					on => actions.SetSetting(widget, texture, TextureStyle.PropertyName.FlipVertically, on), false)
				{
					Tooltip = "Mirrors the image top to bottom, after turning it.",
				},
			]),
			new ConfigGroup("Animation", Animation(widget, actions, texture.Sheet)),
			new ConfigGroup("9-slice", Slicing(widget, actions, texture)),
			new ConfigGroup("Placement", [.. Placement(widget, actions, texture).Select(row => row with
			{
				Shown = () => !texture.Sliced && row.Shown?.Invoke() != false,
			})]),
		];
	}

	// The switch, and while it is on how the picture is cut.
	private static WidgetProperty[] Slicing(OverlayWidget widget, WidgetActions actions,
		TextureStyle texture)
	{
		return [
			new ToggleProperty("9-slice", () => texture.Sliced,
				on => actions.SetSetting(widget, texture, TextureStyle.PropertyName.Sliced, on),
				false)
			{
				Tooltip = "Fits the image around a box of any size: the corners keep their shape, " +
					"the edges and middle stretch or repeat.",
			},
			.. NineSliceRows.Slicing(widget, actions, texture.Slice, () => texture.ImageSize)
				.Select(row => row with { Shown = () => texture.Sliced }),
		];
	}

	// How the image fits, tiles, moves and scrolls.
	private static WidgetProperty[] Placement(OverlayWidget widget, WidgetActions actions,
		TextureStyle texture)
	{
		NumberProperty Number(string label, string tooltip, StringName property, double min,
			double max, double step, float reset) =>
			new(label, min, max, step, () => texture.Get(property).AsSingle(),
				(value, scrolled) => actions.SetSetting(widget, texture, property, (float)value, scrolled),
				Reset: reset, Preview: value => texture.Set(property, (float)value))
			{
				Tooltip = tooltip,
			};

		// Up to one image either way, once there is an image.
		NumberProperty Offset(string label, string tooltip, StringName property, Func<float> side) =>
			Number(label, tooltip, property, -TextureStyle.MaxOffset, TextureStyle.MaxOffset, 1, 0) with
			{
				CurrentMax = () => side(),
				CurrentMin = () => -side(),
				Shown = () => side() > 0,
			};

		ToggleProperty Toggle(string label, string tooltip, StringName property) =>
			new(label, () => texture.Get(property).AsBool(),
				on => actions.SetSetting(widget, texture, property, on), false)
			{
				Tooltip = tooltip,
			};

		return [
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
			Number("Scale", "How big the image is drawn, against its own size. Only while tiling.",
				TextureStyle.PropertyName.Scale, TextureStyle.MinScale, TextureStyle.MaxScale, 0.05, 1) with
			{
				Shown = () => texture.Tiling,
			},
			Offset("Offset X", "How far the image is moved sideways, in pixels of the image itself. " +
				"The most is its width.", TextureStyle.PropertyName.OffsetX, () => texture.ImageSize.X),
			Offset("Offset Y", "How far the image is moved up or down, in pixels of the image itself. " +
				"The most is its height.", TextureStyle.PropertyName.OffsetY, () => texture.ImageSize.Y),
			Number("Scroll speed", "How fast the image moves, in pixels per second. 0 holds it still. " +
				"On a side that doesn't tile, the image leaves the box and shows nothing there until it comes back.",
				TextureStyle.PropertyName.ScrollSpeed, 0, TextureStyle.MaxScrollSpeed, 1, 0),
			Number("Scroll direction", "Which way the image moves, in degrees. 0 is rightward, 90 is downward.",
				TextureStyle.PropertyName.ScrollDirection, 0, 359, 1, 0),
			ScrollDirections(widget, actions, texture),
		];
	}

	// Quick picks for the scroll direction.
	private static ButtonsProperty ScrollDirections(OverlayWidget widget, WidgetActions actions,
		TextureStyle texture)
	{
		ButtonProperty Pick(string label, float degrees) =>
			new(label, () => actions.SetSetting(widget, texture,
				TextureStyle.PropertyName.ScrollDirection, degrees))
			{
				Tooltip = $"Scrolls the image {label.ToLower()}ward.",
			};

		return new("Scroll direction picks",
			[Pick("Left", 180), Pick("Right", 0), Pick("Up", 270), Pick("Down", 90)])
		{
			Tooltip = "",
		};
	}

	private static ToggleProperty Invert(OverlayWidget widget, WidgetActions actions, TextureStyle texture)
	{
		return new ToggleProperty("Invert", () => texture.Invert,
			on => actions.SetSetting(widget, texture, TextureStyle.PropertyName.Invert, on), false)
		{
			Tooltip = "Swaps what the mask cuts: the box shows where the mask image is see-through instead.",
		};
	}
}
