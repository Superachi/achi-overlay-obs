using Godot;

// A sprite sheet and how it plays, saved in a widget's section of the layout file.
// A PNG is cut into cells; a GIF plays as it is. A Godot object, so the edit history
// can change its properties by name.
public partial class SpriteSheet : RefCounted
{
	public const int MaxCell = 4096;
	public const int MaxFrames = 1024;
	public const int MaxFps = 60;
	public const float MinSpeed = 0.1f;
	public const float MaxSpeed = 5;

	// The keys in the layout file are key, key_cell_width and so on.
	private readonly string _key;
	private int _cellWidth;
	private int _cellHeight;
	private int _frames;
	private int _fps = 8;
	private float _speed = 1;

	// Godot needs a constructor without parameters.
	public SpriteSheet() : this("sprite") { }

	public SpriteSheet(string key)
	{
		_key = key;
	}

	// A plain file name in ImageWidget.Folder, or empty for none.
	public string FileName { get; set; } = "";

	// PNG: 0 is the whole image. Larger than the image is cut down when playing.
	public int CellWidth
	{
		get => _cellWidth;
		set => _cellWidth = Mathf.Clamp(value, 0, MaxCell);
	}

	public int CellHeight
	{
		get => _cellHeight;
		set => _cellHeight = Mathf.Clamp(value, 0, MaxCell);
	}

	// PNG: how many cells play, counting from the first. 0 is all.
	public int Frames
	{
		get => _frames;
		set => _frames = Mathf.Clamp(value, 0, MaxFrames);
	}

	// PNG: cells per second.
	public int Fps
	{
		get => _fps;
		set => _fps = Mathf.Clamp(value, 1, MaxFps);
	}

	// GIF: 1 is as the file says.
	public float Speed
	{
		get => _speed;
		set => _speed = Mathf.Clamp(value, MinSpeed, MaxSpeed);
	}

	// Hard-edged pixels when scaled, instead of smoothed ones.
	public bool Pixelated { get; set; }

	// The size of the loaded file in pixels, zero until it is loaded.
	public Vector2I ImageSize { get; set; }

	public bool IsGif => FileName.GetExtension().ToLowerInvariant() == "gif";

	// What the cell size amounts to for the loaded image.
	public int EffectiveCellWidth => Effective(CellWidth, ImageSize.X);

	public int EffectiveCellHeight => Effective(CellHeight, ImageSize.Y);

	private static int Effective(int cell, int whole)
	{
		if (whole <= 0)
			return cell;

		return cell <= 0 ? whole : Mathf.Min(cell, whole);
	}

	// Values missing from the file keep what is already here.
	public void Load(ConfigFile file, string section)
	{
		FileName = file.GetValue(section, _key, FileName).AsString();
		CellWidth = file.GetValue(section, $"{_key}_cell_width", CellWidth).AsInt32();
		CellHeight = file.GetValue(section, $"{_key}_cell_height", CellHeight).AsInt32();
		Frames = file.GetValue(section, $"{_key}_frames", Frames).AsInt32();
		Fps = file.GetValue(section, $"{_key}_fps", Fps).AsInt32();
		Speed = file.GetValue(section, $"{_key}_speed", Speed).AsSingle();
		Pixelated = file.GetValue(section, $"{_key}_pixelated", Pixelated).AsBool();
	}

	public void Save(ConfigFile file, string section)
	{
		file.SetValue(section, _key, FileName);
		file.SetValue(section, $"{_key}_cell_width", CellWidth);
		file.SetValue(section, $"{_key}_cell_height", CellHeight);
		file.SetValue(section, $"{_key}_frames", Frames);
		file.SetValue(section, $"{_key}_fps", Fps);
		file.SetValue(section, $"{_key}_speed", Speed);
		file.SetValue(section, $"{_key}_pixelated", Pixelated);
	}
}
