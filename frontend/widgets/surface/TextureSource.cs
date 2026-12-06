using System.Collections.Generic;
using Godot;

// Loads a stored image as one still texture for a Surface. An animated GIF shows its first frame.
// A file is loaded once and shared by everything that uses it, such as the cards of a chat
// (issue #43): Load counts a user, Release takes one away, and the texture goes with the last.
public static class TextureSource
{
	private static readonly Logger _log = Log.For("Image");
	private static readonly Dictionary<string, Shared> _cache = [];

	private class Shared
	{
		public Texture2D Texture;
		public Vector2 Size;
		public int Users;
	}

	// Null, after logging why, if there is no such file or it can't be drawn. A null
	// result has no user to release.
	public static Texture2D Load(string fileName, out Vector2 size)
	{
		size = Vector2.Zero;
		if (fileName == "")
			return null;

		if (_cache.TryGetValue(fileName, out Shared shared))
		{
			shared.Users++;
			size = shared.Size;
			_log.Debug("Texture \"{File}\" from cache, {Users} users.", fileName, shared.Users);
			return shared.Texture;
		}

		Texture2D texture = Read(fileName, out size);
		if (texture != null)
			_cache[fileName] = new Shared { Texture = texture, Size = size, Users = 1 };

		return texture;
	}

	// Gives back what Load returned. The file is read again if it is needed later.
	public static void Release(string fileName)
	{
		if (!_cache.TryGetValue(fileName, out Shared shared))
			return;

		if (--shared.Users <= 0)
			_cache.Remove(fileName);
	}

	private static Texture2D Read(string fileName, out Vector2 size)
	{
		size = Vector2.Zero;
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
