using System;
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
	private string _file = "";
	private int _cellWidth;
	private int _cellHeight;
	private int _frames;
	private int _fps = 8;
	private float _speed = 1;
	private bool _pixelated;

	// Told after any setting changed, by the user, by undo or by loading.
	public event Action Changed;

	// Godot needs a constructor without parameters.
	public SpriteSheet() : this("sprite") { }

	public SpriteSheet(string key)
	{
		_key = key;
	}

	// A plain file name in ImageContent.Folder, or empty for none.
	public string FileName { get => _file; set => Set(ref _file, value ?? ""); }

	// PNG: 0 is the whole image. Larger than the image is cut down when playing.
	public int CellWidth { get => _cellWidth; set => Set(ref _cellWidth, Mathf.Clamp(value, 0, MaxCell)); }
	public int CellHeight { get => _cellHeight; set => Set(ref _cellHeight, Mathf.Clamp(value, 0, MaxCell)); }

	// PNG: how many cells play, counting from the first. 0 is all.
	public int Frames { get => _frames; set => Set(ref _frames, Mathf.Clamp(value, 0, MaxFrames)); }

	// PNG: cells per second.
	public int Fps { get => _fps; set => Set(ref _fps, Mathf.Clamp(value, 1, MaxFps)); }

	// GIF: 1 is as the file says.
	public float Speed { get => _speed; set => Set(ref _speed, Mathf.Clamp(value, MinSpeed, MaxSpeed)); }

	// Hard-edged pixels when scaled, instead of smoothed ones.
	public bool Pixelated { get => _pixelated; set => Set(ref _pixelated, value); }

	// The size of the loaded file in pixels, zero until it is loaded.
	public Vector2I ImageSize { get; set; }

	// Without making strings, as these are asked every frame.
	public bool IsGif => FileName.EndsWith(".gif", StringComparison.OrdinalIgnoreCase);
	public bool IsPng => FileName.EndsWith(".png", StringComparison.OrdinalIgnoreCase);

	// A GIF, or a PNG cut into cells.
	public bool Animated => IsGif || (IsPng && (CellWidth > 0 || CellHeight > 0));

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
		LoadAnimation(file, section, _key);
		Pixelated = file.GetValue(section, $"{_key}_pixelated", Pixelated).AsBool();
	}

	public void Save(ConfigFile file, string section)
	{
		SaveAnimation(file, section, _key);
		file.SetValue(section, $"{_key}_pixelated", Pixelated);
	}

	// The file and how it is cut and plays, for an owner that keeps the filtering itself.
	public void LoadAnimation(ConfigFile file, string section, string key)
	{
		FileName = file.GetValue(section, key, FileName).AsString();
		CellWidth = file.GetValue(section, $"{key}_cell_width", CellWidth).AsInt32();
		CellHeight = file.GetValue(section, $"{key}_cell_height", CellHeight).AsInt32();
		Frames = file.GetValue(section, $"{key}_frames", Frames).AsInt32();
		Fps = file.GetValue(section, $"{key}_fps", Fps).AsInt32();
		Speed = file.GetValue(section, $"{key}_speed", Speed).AsSingle();
	}

	public void SaveAnimation(ConfigFile file, string section, string key)
	{
		file.SetValue(section, key, FileName);
		file.SetValue(section, $"{key}_cell_width", CellWidth);
		file.SetValue(section, $"{key}_cell_height", CellHeight);
		file.SetValue(section, $"{key}_frames", Frames);
		file.SetValue(section, $"{key}_fps", Fps);
		file.SetValue(section, $"{key}_speed", Speed);
	}

	private void Set<T>(ref T field, T value)
	{
		if (Equals(field, value))
			return;

		field = value;
		Changed?.Invoke();
	}
}
