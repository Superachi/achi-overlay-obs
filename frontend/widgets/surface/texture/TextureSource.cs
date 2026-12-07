using System.Collections.Generic;
using Godot;

// What of a file is loaded: the whole picture, or a sprite sheet cut into cells.
public readonly record struct TextureKey(string File, int CellWidth, int CellHeight, int Frames)
{
	// Only a PNG is cut, so for other files the cutting makes no difference.
	public static TextureKey Of(SpriteSheet sheet) => sheet.FileName.GetExtension().ToLowerInvariant() == "png"
		? new(sheet.FileName, sheet.CellWidth, sheet.CellHeight, sheet.Frames)
		: new(sheet.FileName, 0, 0, 0);

	public bool Cut => CellWidth > 0 || CellHeight > 0;
}

// Frames (one for a still picture), the size of one, and the size of the whole file.
public record TextureFrames(SpriteFrames Frames, Vector2 Size, Vector2I FileSize);

// Loads a stored image as the frames of a Surface's layer: a still picture, a GIF or a PNG
// sprite sheet. Each frame has a texture of its own, so tiling doesn't bleed into the next
// cell. Loaded once and shared by everything that uses it, such as the cards of a chat
// (issue #43): Load counts a user, Release takes one away, and they go with the last.
public static class TextureSource
{
	private static readonly Logger _log = Log.For("Image");
	private static readonly Dictionary<TextureKey, Shared> _cache = [];

	private class Shared
	{
		public TextureFrames Frames;
		public int Users;
	}

	// Null, after logging why, if there is no such file or it can't be drawn. A null
	// result has no user to release.
	public static TextureFrames Load(TextureKey key)
	{
		if (key.File == "")
			return null;

		if (_cache.TryGetValue(key, out Shared shared))
		{
			shared.Users++;
			_log.Debug("Texture \"{File}\" from cache, {Users} users.", key.File, shared.Users);
			return shared.Frames;
		}

		TextureFrames frames = Read(key);
		if (frames != null)
			_cache[key] = new Shared { Frames = frames, Users = 1 };

		return frames;
	}

	// Gives back what Load returned. The file is read again if it is needed later.
	public static void Release(TextureKey key)
	{
		if (!_cache.TryGetValue(key, out Shared shared))
			return;

		if (--shared.Users <= 0)
			_cache.Remove(key);
	}

	private static TextureFrames Read(TextureKey key)
	{
		string path = ImageWidget.Folder + key.File;
		if (!FileAccess.FileExists(path))
		{
			_log.Warning("Texture \"{File}\" is missing.", key.File);
			return null;
		}

		bool animated = key.Cut || path.GetExtension().ToLowerInvariant() == "gif";
		TextureFrames frames = animated ? ReadSheet(key) : ReadStill(key.File, path);
		if (frames != null)
		{
			_log.Info("Loaded texture \"{File}\" ({Width}x{Height}, {Count} frames).", key.File,
				(int)frames.Size.X, (int)frames.Size.Y, frames.Frames.GetFrameCount(GifSprite.Animation));
		}

		return frames;
	}

	// SpriteSheetFrames logs why a file can't be used.
	private static TextureFrames ReadSheet(TextureKey key)
	{
		var sheet = new SpriteSheet
		{
			FileName = key.File,
			CellWidth = key.CellWidth,
			CellHeight = key.CellHeight,
			Frames = key.Frames,
		};
		SpriteFrames frames = new SpriteSheetFrames().Build(sheet, out Vector2 size, ownTextures: true);
		if (frames == null)
			return null;

		if (frames.GetFrameCount(GifSprite.Animation) == 0)
		{
			_log.Warning("Texture \"{File}\" has no frames.", key.File);
			return null;
		}

		return new TextureFrames(frames, size, sheet.ImageSize);
	}

	private static TextureFrames ReadStill(string fileName, string path)
	{
		Image image = ImageLoader.Load(path, out Vector2 size);
		if (image == null)
		{
			_log.Warning("Texture \"{File}\" is not a readable picture.", fileName);
			return null;
		}

		var frames = new SpriteFrames();
		// Made here, as mipmaps and see-through edges need it.
		frames.AddFrame(GifSprite.Animation, ImageBlur.CreateTexture(image));
		return new TextureFrames(frames, size, (Vector2I)size);
	}
}
