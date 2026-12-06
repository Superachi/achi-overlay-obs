using System;
using Godot;

// The settings rows of a 9-slice picture, for any widget that holds a SpriteSheet and a
// NineSliceStyle: Image (the file and how it plays) and Slicing (how it is cut and
// drawn), each for a tab of its own.
public static class NineSliceRows
{
	// The groups of the Image tab: the file and filtering, then the animation.
	// newImage is called after a file is chosen.
	public static ConfigGroup[] Image(OverlayWidget widget, WidgetActions actions,
		SpriteSheet sheet, System.Action newImage = null)
	{
		void Set(StringName property, Variant value, bool scrolled)
		{
			if (property == SpriteSheet.PropertyName.FileName && value.AsString() != "")
			{
				SetImage(widget, actions, sheet, value.AsString());
				newImage?.Invoke();
				return;
			}

			actions.SetSetting(widget, sheet, property, value, scrolled);
		}

		return [
			new ConfigGroup(null, [.. SpriteSheetRows.File("Image", sheet, Set),
				.. SpriteSheetRows.Filtering(sheet, Set)]),
			new ConfigGroup("Animation", SpriteSheetRows.Animation(sheet, Set)),
		];
	}

	// Chooses a new picture, as one undo step. The cutting belonged to the old one, so it
	// starts over: the whole image, all cells.
	public static void SetImage(OverlayWidget widget, WidgetActions actions, SpriteSheet sheet,
		string fileName)
	{
		actions.SetSettings(widget, sheet, [
			(SpriteSheet.PropertyName.FileName, fileName),
			(SpriteSheet.PropertyName.CellWidth, 0),
			(SpriteSheet.PropertyName.CellHeight, 0),
			(SpriteSheet.PropertyName.Frames, 0),
		]);
	}

	// The borders go up to the size of one picture, once there is one.
	public static WidgetProperty[] Slicing(OverlayWidget widget, WidgetActions actions,
		SpriteSheet sheet, NineSliceStyle style)
	{
		double Limit(int cell) => cell > 0 ? Math.Min(cell, NineSliceStyle.MaxBorder) : NineSliceStyle.MaxBorder;


		NumberProperty Number(string label, string tooltip, StringName property, int min, int max,
			int reset, Func<double> currentMax = null) =>
			new(label, min, max, 1, () => style.Get(property).AsInt32(),
				(value, scrolled) => actions.SetSetting(widget, style, property, (int)value, scrolled),
				Reset: reset, Preview: value => style.Set(property, (int)value))
			{
				Tooltip = tooltip,
				CurrentMax = currentMax,
			};

		ChoiceProperty Fill(string label, string tooltip, StringName property, System.Func<bool> tiled) =>
			new(label, ["Stretch", "Tile"], () => tiled() ? 1 : 0,
				choice => actions.SetSetting(widget, style, property, choice == 1), Reset: 0)
			{
				Tooltip = tooltip,
			};

		const string border = "How much of the picture is kept as it is at the {0}, in pixels of the image.";
		return [
			Number("Border left", string.Format(border, "left edge"),
				NineSliceStyle.PropertyName.BorderLeft, 0, NineSliceStyle.MaxBorder, 0,
				() => Limit(sheet.EffectiveCellWidth)),
			Number("Border top", string.Format(border, "top edge"),
				NineSliceStyle.PropertyName.BorderTop, 0, NineSliceStyle.MaxBorder, 0,
				() => Limit(sheet.EffectiveCellHeight)),
			Number("Border right", string.Format(border, "right edge"),
				NineSliceStyle.PropertyName.BorderRight, 0, NineSliceStyle.MaxBorder, 0,
				() => Limit(sheet.EffectiveCellWidth)),
			Number("Border bottom", string.Format(border, "bottom edge"),
				NineSliceStyle.PropertyName.BorderBottom, 0, NineSliceStyle.MaxBorder, 0,
				() => Limit(sheet.EffectiveCellHeight)),
			Number("Image scale", "Draws the picture this many times bigger, so the borders get thicker. The box keeps its size.",
				NineSliceStyle.PropertyName.ImageScale, 1, NineSliceStyle.MaxScale, 1),
			Fill("Horizontal", "How the top and bottom edges and the middle fill the width: stretch, or repeat.",
				NineSliceStyle.PropertyName.TileHorizontal, () => style.TileHorizontal),
			Fill("Vertical", "How the left and right edges and the middle fill the height: stretch, or repeat.",
				NineSliceStyle.PropertyName.TileVertical, () => style.TileVertical),
			new ToggleProperty("Draw center", () => style.DrawCenter,
				on => actions.SetSetting(widget, style, NineSliceStyle.PropertyName.DrawCenter, on), true)
			{
				Tooltip = "Off leaves the middle see-through, so only the border shows.",
			},
		];
	}
}
