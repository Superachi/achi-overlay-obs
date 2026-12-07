using Godot;

// Keeps a TextureStyle's sizes right while its settings are open, which their limits
// follow. A surface sets them as it draws, but there may be none, as for the cards of an
// empty chat. Add it to the settings' page; it holds the image only while it is there.
public partial class TextureMeasure : Node
{
	private readonly TextureStyle _texture;
	// The whole file, which is shared with any surface that draws it uncut.
	private TextureKey _key = new("", 0, 0, 0);
	private TextureFrames _frames;

	// Godot needs a constructor without parameters.
	public TextureMeasure() { }

	public TextureMeasure(TextureStyle texture)
	{
		_texture = texture;
	}

	public override void _EnterTree() => Measure();

	public override void _Process(double delta) => Measure();

	public override void _ExitTree()
	{
		Release();
		_key = new("", 0, 0, 0);
	}

	private void Measure()
	{
		SpriteSheet sheet = _texture.Sheet;
		if (_key.File != sheet.FileName)
		{
			Release();
			_key = new(sheet.FileName, 0, 0, 0);
			_frames = TextureSource.Load(_key);
		}

		sheet.ImageSize = _frames?.FileSize ?? Vector2I.Zero;
		// One cell of a PNG, which is worked out here rather than cut.
		Vector2 size = _frames == null ? Vector2.Zero
			: sheet.IsPng ? new Vector2(sheet.EffectiveCellWidth, sheet.EffectiveCellHeight)
			: _frames.Size;
		_texture.ImageSize = _texture.Turned(size);
	}

	private void Release()
	{
		if (_frames != null)
			TextureSource.Release(_key);

		_frames = null;
	}
}
