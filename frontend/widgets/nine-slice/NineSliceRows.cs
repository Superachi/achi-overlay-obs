using System;
using Godot;

// The settings rows of a NineSliceStyle: how a picture is cut and drawn. TextureRows lists
// them under its 9-slice switch.
public static class NineSliceRows
{
	// The borders go up to the size of one picture, once there is one.
	public static WidgetProperty[] Slicing(OverlayWidget widget, WidgetActions actions,
		NineSliceStyle style, Func<Vector2> picture)
	{
		double Limit(float side) => side > 0 ? Math.Min(side, NineSliceStyle.MaxBorder) : NineSliceStyle.MaxBorder;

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
				() => Limit(picture().X)),
			Number("Border top", string.Format(border, "top edge"),
				NineSliceStyle.PropertyName.BorderTop, 0, NineSliceStyle.MaxBorder, 0,
				() => Limit(picture().Y)),
			Number("Border right", string.Format(border, "right edge"),
				NineSliceStyle.PropertyName.BorderRight, 0, NineSliceStyle.MaxBorder, 0,
				() => Limit(picture().X)),
			Number("Border bottom", string.Format(border, "bottom edge"),
				NineSliceStyle.PropertyName.BorderBottom, 0, NineSliceStyle.MaxBorder, 0,
				() => Limit(picture().Y)),
			Number("Image scale", "Draws the picture this many times bigger, so the borders get thicker. The box keeps its size.",
				NineSliceStyle.PropertyName.ImageScale, 1, NineSliceStyle.MaxScale, 1),
			Fill("Edges horizontally", "How the top and bottom edges and the middle fill the width: stretch, or repeat.",
				NineSliceStyle.PropertyName.TileHorizontal, () => style.TileHorizontal),
			Fill("Edges vertically", "How the left and right edges and the middle fill the height: stretch, or repeat.",
				NineSliceStyle.PropertyName.TileVertical, () => style.TileVertical),
			new ToggleProperty("Draw center", () => style.DrawCenter,
				on => actions.SetSetting(widget, style, NineSliceStyle.PropertyName.DrawCenter, on), true)
			{
				Tooltip = "Off leaves the middle see-through, so only the border shows.",
			},
		];
	}
}
