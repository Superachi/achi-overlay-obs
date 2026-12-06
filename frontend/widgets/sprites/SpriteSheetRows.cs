using System;
using Godot;

// The settings of one sprite sheet, in a widget's menu: its file, then the settings
// that apply to the kind of file. set is told how to make a change that counts: a
// property, its value, and whether it is part of a run of scrolling.
public static class SpriteSheetRows
{
	// All of them, for one page.
	public static WidgetProperty[] Create(string label, SpriteSheet sheet,
		Action<StringName, Variant, bool> set)
	{
		return [.. File(label, sheet, set), .. Animation(sheet, set), .. Filtering(sheet, set)];
	}

	// The file row.
	public static WidgetProperty[] File(string label, SpriteSheet sheet,
		Action<StringName, Variant, bool> set)
	{
		return [
			new ImageFileProperty(label, () => sheet.FileName,
				file => set(SpriteSheet.PropertyName.FileName, file, false))
			{
				Tooltip = "A PNG sheet of equal cells, or a GIF. Drop it here or browse for it.",
				Extensions = ["png", "gif"],
				Prompt = "Drag a PNG or GIF here",
			},
		];
	}

	// How a sheet is cut and plays, each row only shown for its kind of file.
	public static WidgetProperty[] Animation(SpriteSheet sheet, Action<StringName, Variant, bool> set)
	{
		return [
			Number("Cell width", 1, SpriteSheet.MaxCell, () => sheet.EffectiveCellWidth, null,
				SpriteSheet.PropertyName.CellWidth, set, v => sheet.CellWidth = v,
				"The width of one picture in the sheet, in pixels.", sheet, png: true),
			Number("Cell height", 1, SpriteSheet.MaxCell, () => sheet.EffectiveCellHeight, null,
				SpriteSheet.PropertyName.CellHeight, set, v => sheet.CellHeight = v,
				"The height of one picture in the sheet, in pixels.", sheet, png: true),
			Number("Frames", 0, SpriteSheet.MaxFrames, () => sheet.Frames, 0,
				SpriteSheet.PropertyName.Frames, set, v => sheet.Frames = v,
				"How many cells play, counting from the first. 0 plays them all.", sheet, png: true),
			Number("Frames per second", 1, SpriteSheet.MaxFps, () => sheet.Fps, 8,
				SpriteSheet.PropertyName.Fps, set, v => sheet.Fps = v,
				"How many cells show each second.", sheet, png: true),
			new NumberProperty("Speed", SpriteSheet.MinSpeed, SpriteSheet.MaxSpeed, 0.1,
				() => sheet.Speed,
				(value, scrolled) => set(SpriteSheet.PropertyName.Speed, (float)value, scrolled),
				Reset: 1, Preview: value => sheet.Speed = (float)value)
			{
				Tooltip = "How fast the GIF plays. 1 is as the file says.",
				Shown = () => sheet.IsGif,
			},
		];
	}

	public static WidgetProperty[] Filtering(SpriteSheet sheet, Action<StringName, Variant, bool> set)
	{
		return [
			new ChoiceProperty("Filtering", ["Smooth", "Pixelated"], () => sheet.Pixelated ? 1 : 0,
				choice => set(SpriteSheet.PropertyName.Pixelated, choice == 1, false), Reset: 0)
			{
				Tooltip = "How it looks when scaled. Pixelated keeps pixel art sharp.",
			},
		];
	}

	// A whole number that only applies to a PNG.
	private static NumberProperty Number(string label, int min, int max, Func<int> get, int? reset,
		StringName property, Action<StringName, Variant, bool> set, Action<int> preview,
		string tooltip, SpriteSheet sheet, bool png)
	{
		return new NumberProperty(label, min, max, 1, () => get(),
			(value, scrolled) => set(property, (int)value, scrolled),
			Reset: reset, Preview: value => preview((int)value))
		{
			Tooltip = tooltip,
			Shown = () => sheet.IsGif != png,
		};
	}
}
