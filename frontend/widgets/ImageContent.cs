using Godot;

// Creates the node that draws an image file: still or animated.
public static class ImageContent
{
	private static readonly Logger _log = Log.For("Image");

	// Where our copies of images are stored.
	public const string Folder = "user://images/";

	// What can be drawn. GIF animates; the others are loaded by ImageLoader.
	public static readonly string[] Extensions = ["png", "jpg", "jpeg", "gif", "ico", "svg"];

	private static CanvasItem CreateAnimated(string path, out Vector2 size)
	{
		size = Vector2.Zero;
		// SkiaSharp doesn't understand "user://" paths.
		GifAnimation gif = GifDecoder.Decode(ProjectSettings.GlobalizePath(path), out string error);

		if (gif == null)
		{
			// The file name only: a dropped file arrives with its full path.
			_log.Warning("Could not decode \"{File}\": {Reason}.", path.GetFile(), error);
			return null;
		}

		size = new Vector2(gif.Width, gif.Height);
		return GifSprite.Create(gif);
	}

	// The picture's own size in pixels, or zero, after logging why, if it can't be used.
	public static Vector2 SizeOf(string path)
	{
		CanvasItem content = Create(path, out Vector2 size);
		content?.Free();
		return content is null ? Vector2.Zero : size;
	}

	// Returns null, after logging why, if the file can't be used.
	// svgSide is as in ImageLoader.Load.
	public static CanvasItem Create(string path, out Vector2 size, int svgSide = 0)
	{
		size = Vector2.Zero;
		if (path.GetExtension().ToLowerInvariant() == "gif")
			return CreateAnimated(path, out size);

		Image image = ImageLoader.Load(path, out size, svgSide);
		if (image == null)
		{
			_log.Warning("\"{File}\" is not a readable PNG, JPG, GIF, ICO or SVG.", path.GetFile());
			return null;
		}

		// Drawn at the picture's own size, whatever the texture's (an SVG's differs).
		return new TextureRect
		{
			Texture = ImageTextures.CreateTexture(image),
			ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
			StretchMode = TextureRect.StretchModeEnum.Scale,
			Size = size,
		};
	}
}
