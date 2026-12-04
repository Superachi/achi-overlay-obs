using Godot;

// Creates the node that draws an image file: still or animated.
public static class ImageContent
{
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
		string extension = path.GetExtension().ToLowerInvariant();

		if (extension == "gif")
			return CreateAnimated(path, out size);

		Image image = extension is "png" or "jpg" or "jpeg" ? Image.LoadFromFile(path) : null;
		if (image == null || image.IsEmpty())
		{
			Log.Warning($"\"{path}\" is not a readable PNG, JPG or GIF.");
			return null;
		}

		size = image.GetSize();
		return new TextureRect { Texture = ImageBlur.CreateTexture(image) };
	}
}
