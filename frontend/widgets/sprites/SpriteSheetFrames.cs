using Godot;

// Builds the frames of a sprite sheet. Keeps the file it loaded last, so changing the
// cell size, which happens often while dragging a slider, doesn't read it again.
public class SpriteSheetFrames
{
	private static readonly Logger _log = Log.For("Image");

	private string _loaded;
	private ImageTexture _texture;
	private Image _image;
	private SpriteFrames _gif;
	private Vector2I _size;

	// Frames for the sheet as it is now, or null, after logging why, if its file can't
	// be used. Sets the sheet's ImageSize, and size to what one frame covers.
	// A PNG's cells run left to right, then top to bottom; the remainder is ignored.
	// ownTextures gives each cell a texture of its own instead of a region of the sheet,
	// for drawing that would otherwise bleed into the next cell (smooth filtering, tiling).
	public SpriteFrames Build(SpriteSheet sheet, out Vector2 size, bool ownTextures = false)
	{
		size = Vector2.Zero;
		if (sheet.FileName == "")
			return null;

		// A copy of the image is only kept for cutting out cells of their own.
		bool needsImage = ownTextures && sheet.FileName.GetExtension().ToLowerInvariant() != "gif";
		if ((_loaded != sheet.FileName || needsImage && _image is null) && !Load(sheet.FileName, ownTextures))
			return null;

		sheet.ImageSize = _size;

		if (_gif is not null)
		{
			size = _size;
			return _gif;
		}

		int width = sheet.EffectiveCellWidth;
		int height = sheet.EffectiveCellHeight;
		size = new Vector2(width, height);
		return Cut(sheet, width, height, ownTextures);
	}

	private SpriteFrames Cut(SpriteSheet sheet, int width, int height, bool ownTextures)
	{
		int columns = _size.X / width;
		int total = columns * (_size.Y / height);
		// Tiny cells in a large sheet would otherwise be millions of frames.
		int count = Mathf.Min(sheet.Frames == 0 ? total : Mathf.Min(sheet.Frames, total), SpriteSheet.MaxFrames);

		var frames = new SpriteFrames();
		frames.SetAnimationSpeed(GifSprite.Animation, sheet.Fps);
		frames.SetAnimationLoop(GifSprite.Animation, true);

		for (int i = 0; i < count; i++)
		{
			var region = new Rect2I(i % columns * width, i / columns * height, width, height);
			Texture2D cell = ownTextures
				? ImageTextures.CreateTexture(_image.GetRegion(region))
				: new AtlasTexture { Atlas = _texture, Region = region };
			frames.AddFrame(GifSprite.Animation, cell);
		}

		return frames;
	}

	// Remembers nothing of the old file if the new one fails.
	private bool Load(string fileName, bool keepImage)
	{
		_loaded = null;
		_texture = null;
		_image = null;
		_gif = null;

		string path = ImageContent.Folder + fileName;
		if (!FileAccess.FileExists(path))
		{
			// The file name only: a dropped file arrives with its full path.
			_log.Warning("Sprite file \"{File}\" does not exist.", path.GetFile());
			return false;
		}

		bool loaded = fileName.GetExtension().ToLowerInvariant() == "gif"
			? LoadGif(path)
			: LoadPng(path, keepImage);

		if (loaded)
			_loaded = fileName;

		return loaded;
	}

	private bool LoadGif(string path)
	{
		// SkiaSharp doesn't understand "user://" paths.
		GifAnimation gif = GifDecoder.Decode(ProjectSettings.GlobalizePath(path), out string error);
		if (gif == null)
		{
			_log.Warning("Could not decode \"{File}\": {Reason}.", path.GetFile(), error);
			return false;
		}

		_gif = GifSprite.CreateFrames(gif);
		_size = new Vector2I(gif.Width, gif.Height);
		return true;
	}

	private bool LoadPng(string path, bool keepImage)
	{
		Image image = path.GetExtension().ToLowerInvariant() == "png" ? Image.LoadFromFile(path) : null;
		if (image == null || image.IsEmpty())
		{
			_log.Warning("\"{File}\" is not a readable PNG or GIF.", path.GetFile());
			return false;
		}

		_size = image.GetSize();
		// Kept without mipmaps, for cutting cells out of.
		_image = keepImage ? (Image)image.Duplicate() : null;
		_texture = ImageTextures.CreateTexture(image);
		return true;
	}
}
