using Godot;

// The settings rows of a 9-slice picture, for any widget that holds a SpriteSheet and a
// NineSliceStyle: Image (the file and how it plays) and Slicing (how it is cut and
// drawn), each for a tab of its own.
public static class NineSliceRows
{
	// newImage is called after a file is chosen.
	public static WidgetProperty[] Image(OverlayWidget widget, WidgetActions actions,
		SpriteSheet sheet, System.Action newImage = null)
	{
		return SpriteSheetRows.Create("Image", sheet, (property, value, scrolled) =>
		{
			actions.SetSetting(widget, sheet, property, value, scrolled);
			if (property == SpriteSheet.PropertyName.FileName && sheet.FileName != "")
				newImage?.Invoke();
		});
	}

	public static WidgetProperty[] Slicing(OverlayWidget widget, WidgetActions actions,
		NineSliceStyle style)
	{

		NumberProperty Number(string label, string tooltip, StringName property, int min, int max,
			int reset) =>
			new(label, min, max, 1, () => style.Get(property).AsInt32(),
				(value, scrolled) => actions.SetSetting(widget, style, property, (int)value, scrolled),
				Reset: reset, Preview: value => style.Set(property, (int)value))
			{
				Tooltip = tooltip,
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
				NineSliceStyle.PropertyName.BorderLeft, 0, NineSliceStyle.MaxBorder, 0),
			Number("Border top", string.Format(border, "top edge"),
				NineSliceStyle.PropertyName.BorderTop, 0, NineSliceStyle.MaxBorder, 0),
			Number("Border right", string.Format(border, "right edge"),
				NineSliceStyle.PropertyName.BorderRight, 0, NineSliceStyle.MaxBorder, 0),
			Number("Border bottom", string.Format(border, "bottom edge"),
				NineSliceStyle.PropertyName.BorderBottom, 0, NineSliceStyle.MaxBorder, 0),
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
