using System;
using Godot;

// How an image is cut and drawn as a 9-slice: the four borders, how much it is scaled
// up, how the edges and middle fill their space, and whether the middle is drawn.
// A Godot object, so the edit history can change its properties by name. Saved in the
// widget's section.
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

	// Told after any value changed, by the user, by undo or by loading.
	public event Action Changed;

	// In pixels of the image, not of the screen: Image scale makes them thicker.
	public int BorderLeft { get => _borderLeft; set => Set(ref _borderLeft, Clamp(value)); }
	public int BorderTop { get => _borderTop; set => Set(ref _borderTop, Clamp(value)); }
	public int BorderRight { get => _borderRight; set => Set(ref _borderRight, Clamp(value)); }
	public int BorderBottom { get => _borderBottom; set => Set(ref _borderBottom, Clamp(value)); }

	// Draws the image this many times bigger, without changing the size of the box.
	public int ImageScale { get => _imageScale; set => Set(ref _imageScale, Mathf.Clamp(value, 1, MaxScale)); }

	// The top and bottom edges, and the middle, repeat instead of stretching sideways.
	public bool TileHorizontal { get => _tileHorizontal; set => Set(ref _tileHorizontal, value); }

	// The left and right edges, and the middle, repeat instead of stretching up and down.
	public bool TileVertical { get => _tileVertical; set => Set(ref _tileVertical, value); }

	// Off leaves the middle see-through, for a border only.
	public bool DrawCenter { get => _drawCenter; set => Set(ref _drawCenter, value); }

	// The borders as drawn, in pixels of the image: left, top, right, bottom. Those that
	// together are wider than the picture, or than the box once scaled up, shrink to fit.
	public Vector4 Fitted(Vector2 picture, Vector2 box)
	{
		Vector2 drawn = box / ImageScale;
		(int left, int right) = Fit(BorderLeft, BorderRight, Room(picture.X, drawn.X));
		(int top, int bottom) = Fit(BorderTop, BorderBottom, Room(picture.Y, drawn.Y));
		return new Vector4(left, top, right, bottom);
	}

	// The smaller of the picture and the box, both in pixels of the image.
	private static float Room(float picture, float box) => picture > 0 ? Mathf.Min(picture, box) : box;

	private static (int, int) Fit(int start, int end, float whole)
	{
		if (whole <= 0 || start + end <= whole)
			return (start, end);

		float shrink = whole / (start + end);
		return (Mathf.FloorToInt(start * shrink), Mathf.FloorToInt(end * shrink));
	}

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

	private void Set<T>(ref T field, T value)
	{
		if (Equals(field, value))
			return;

		field = value;
		Changed?.Invoke();
	}
}
