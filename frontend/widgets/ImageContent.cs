using Godot;

// Creates the node that draws an image file: still or animated.
public static class ImageContent
{
	// What can be drawn. GIF animates; the others are loaded by ImageLoader.
	public static readonly string[] Extensions = ["png", "jpg", "jpeg", "gif", "ico", "svg"];

	private static CanvasItem CreateAnimated(string path, out Vector2 size)
	{
		size = Vector2.Zero;
		// SkiaSharp doesn't understand "user://" paths.
		GifAnimation gif = GifDecoder.Decode(ProjectSettings.GlobalizePath(path), out string error);

		if (gif == null)
		{
			Log.Warning($"Could not decode \"{path}\": {error}.");
			return null;
		}

		size = new Vector2(gif.Width, gif.Height);
		return GifSprite.Create(gif);
	}

	// Returns null, after logging why, if the file can't be used.
	public static CanvasItem Create(string path, out Vector2 size)
	{
		size = Vector2.Zero;
		if (path.GetExtension().ToLowerInvariant() == "gif")
			return CreateAnimated(path, out size);

		Image image = ImageLoader.Load(path, out size);
		if (image == null)
		{
			Log.Warning($"\"{path}\" is not a readable PNG, JPG, GIF, ICO or SVG.");
			return null;
		}

		// Drawn at the picture's own size, whatever the texture's (an SVG's is larger).
		return new TextureRect
		{
			Texture = ImageBlur.CreateTexture(image),
			ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
			StretchMode = TextureRect.StretchModeEnum.Scale,
			Size = size,
		};
	}
}
