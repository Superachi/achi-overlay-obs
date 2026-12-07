using Godot;

// Where a texture sits in a Surface's box: the top left of one picture and its drawn
// size, in the box's pixels. The shader repeats it where the style tiles.
public static class TextureLayout
{
	public static (Vector2 Origin, Vector2 Extent) Place(Vector2 box, Vector2 image,
		TextureStyle style, Vector2 scroll)
	{
		Vector2 extent;
		Vector2 origin;
		if (style.Tiling)
		{
			// Tiles from the top left; an axis that doesn't tile has its one picture in the middle.
			extent = image * style.Scale;
			origin = new Vector2(style.TileHorizontally ? 0 : (box.X - extent.X) / 2,
				style.TileVertically ? 0 : (box.Y - extent.Y) / 2);
		}
		else if (style.Fit == TextureStyle.Stretch)
		{
			extent = box;
			origin = Vector2.Zero;
		}
		else
		{
			// The whole box is covered, so the longer side of the picture is cropped.
			float fill = Mathf.Max(box.X / image.X, box.Y / image.Y);
			extent = image * fill;
			origin = (box - extent) / 2;
		}

		extent = extent.Max(Vector2.One);
		// The offset is in the image's own pixels, so it follows the scale.
		Vector2 offset = style.Offset * extent / image;
		Vector2 moving = style.ScrollSpeed > 0 ? style.ScrollVector : Vector2.Zero;
		for (int axis = 0; axis < 2; axis++)
		{
			bool tiles = axis == 0 ? style.TileHorizontally : style.TileVertically;
			// Where it scrolls without tiling, the picture runs from just outside one side of
			// the box to just outside the other, so it enters again as it leaves: the offset
			// has no say there.
			origin[axis] = !tiles && moving[axis] != 0
				? scroll[axis] - extent[axis]
				: origin[axis] + offset[axis] + scroll[axis];
		}

		return (origin, extent);
	}

	// The box that holds one whole picture at the size it is drawn now: for a 9-slice and
	// while tiling at its scale, else as large as it takes to cover the box, as Fill draws it.
	public static Vector2 WholePicture(Vector2 box, Vector2 image, TextureStyle style)
	{
		if (style.Sliced)
			return image * style.Slice.ImageScale;

		if (style.Tiling)
			return image * style.Scale;

		return image * Mathf.Max(box.X / image.X, box.Y / image.Y);
	}

	// How far the picture has gone before it is back where it started: one picture on a
	// tiling axis, else it has to leave the box and come in the other side.
	public static Vector2 Period(Vector2 box, Vector2 extent, TextureStyle style)
	{
		return new Vector2(style.TileHorizontally ? extent.X : box.X + extent.X,
			style.TileVertically ? extent.Y : box.Y + extent.Y);
	}
}
