using Godot;

// Loads a stored image as one still texture for a Surface. An animated GIF shows its first frame.
public static class TextureSource
{
	private static readonly Logger _log = Log.For("Image");

	// Null, after logging why, if there is no such file or it can't be drawn.
	public static Texture2D Load(string fileName, out Vector2 size)
	{
		size = Vector2.Zero;
		if (fileName == "")
			return null;

		string path = ImageWidget.Folder + fileName;
		if (!FileAccess.FileExists(path))
		{
			_log.Warning("Texture \"{File}\" is missing.", fileName);
			return null;
		}

		Image image;
		if (path.GetExtension().ToLowerInvariant() == "gif")
		{
			// SkiaSharp doesn't understand "user://" paths.
			GifAnimation gif = GifDecoder.Decode(ProjectSettings.GlobalizePath(path), out string error);
			if (gif == null || gif.Frames.Length == 0)
			{
				_log.Warning("Could not decode texture \"{File}\": {Reason}.", fileName, error);
				return null;
			}

			size = new Vector2(gif.Width, gif.Height);
			image = Image.CreateFromData(gif.Width, gif.Height, false, Image.Format.Rgba8, gif.Frames[0].Rgba);
		}
		else
		{
			image = ImageLoader.Load(path, out size);
			if (image == null)
			{
				_log.Warning("Texture \"{File}\" is not a readable picture.", fileName);
				return null;
			}
		}

		_log.Info("Loaded texture \"{File}\" ({Width}x{Height}).", fileName, (int)size.X, (int)size.Y);
		// Made here, as mipmaps and see-through edges need it.
		return ImageBlur.CreateTexture(image);
	}
}
