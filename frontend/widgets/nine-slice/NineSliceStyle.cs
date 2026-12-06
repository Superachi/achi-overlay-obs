using Godot;

// How an image is cut and drawn as a 9-slice: the four borders, how much it is scaled
// up, how the edges and middle fill their space, and whether the middle is drawn.
// A Godot object, so the edit history can change its properties by name. Saved in the
// widget's section. Nothing is told of changes: NineSlice looks at it every frame.
public partial class NineSliceStyle : RefCounted
{
	public const int MaxBorder = SpriteSheet.MaxCell;
	public const int MaxScale = 16;

	private int _borderLeft;
	private int _borderTop;
	private int _borderRight;
	private int _borderBottom;
	private int _imageScale = 1;
	private bool _tileHorizontal;
	private bool _tileVertical;
	private bool _drawCenter = true;

	// In pixels of the image, not of the screen: Image scale makes them thicker.
	public int BorderLeft { get => _borderLeft; set => _borderLeft = Clamp(value); }
	public int BorderTop { get => _borderTop; set => _borderTop = Clamp(value); }
	public int BorderRight { get => _borderRight; set => _borderRight = Clamp(value); }
	public int BorderBottom { get => _borderBottom; set => _borderBottom = Clamp(value); }

	// Draws the image this many times bigger, without changing the size of the box.
	public int ImageScale { get => _imageScale; set => _imageScale = Mathf.Clamp(value, 1, MaxScale); }

	// The top and bottom edges, and the middle, repeat instead of stretching sideways.
	public bool TileHorizontal { get => _tileHorizontal; set => _tileHorizontal = value; }

	// The left and right edges, and the middle, repeat instead of stretching up and down.
	public bool TileVertical { get => _tileVertical; set => _tileVertical = value; }

	// Off leaves the middle see-through, for a border only.
	public bool DrawCenter { get => _drawCenter; set => _drawCenter = value; }

	// Values missing from the file keep what is already here.
	public void Load(ConfigFile file, string section, string prefix)
	{
		BorderLeft = file.GetValue(section, $"{prefix}_border_left", BorderLeft).AsInt32();
		BorderTop = file.GetValue(section, $"{prefix}_border_top", BorderTop).AsInt32();
		BorderRight = file.GetValue(section, $"{prefix}_border_right", BorderRight).AsInt32();
		BorderBottom = file.GetValue(section, $"{prefix}_border_bottom", BorderBottom).AsInt32();
		ImageScale = file.GetValue(section, $"{prefix}_scale", ImageScale).AsInt32();
		TileHorizontal = file.GetValue(section, $"{prefix}_tile_horizontal", TileHorizontal).AsBool();
		TileVertical = file.GetValue(section, $"{prefix}_tile_vertical", TileVertical).AsBool();
		DrawCenter = file.GetValue(section, $"{prefix}_draw_center", DrawCenter).AsBool();
	}

	public void Save(ConfigFile file, string section, string prefix)
	{
		file.SetValue(section, $"{prefix}_border_left", BorderLeft);
		file.SetValue(section, $"{prefix}_border_top", BorderTop);
		file.SetValue(section, $"{prefix}_border_right", BorderRight);
		file.SetValue(section, $"{prefix}_border_bottom", BorderBottom);
		file.SetValue(section, $"{prefix}_scale", ImageScale);
		file.SetValue(section, $"{prefix}_tile_horizontal", TileHorizontal);
		file.SetValue(section, $"{prefix}_tile_vertical", TileVertical);
		file.SetValue(section, $"{prefix}_draw_center", DrawCenter);
	}

	private static int Clamp(int border) => Mathf.Clamp(border, 0, MaxBorder);
}
