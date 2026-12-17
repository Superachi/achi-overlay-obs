using System;
using Godot;

// How an image fills a Surface: how it fits, tiles, scrolls and is tinted. A Godot
// object, so the edit history can change its properties by name. The corners, the
// mask and the tint colours are the surface's own SurfaceStyle: the mask is its
// gradient's see-through ends, the tint its colours.
public partial class TextureStyle : RefCounted
{
	public const float MinScale = 0.05f;
	public const float MaxScale = 10;
	public const float MaxScrollSpeed = 2000;
	// The most an offset can be, whatever the image: its rows narrow it to the image's size.
	public const float MaxOffset = 16384;
	public const float MaxBlur = 64;

	public const int Stretch = 0;
	public const int Fill = 1;

	private int _fit = Fill;
	private bool _tileH;
	private bool _tileV;
	private float _scale = 1;
	private float _scrollSpeed;
	private float _scrollDirection;
	private bool _tint;
	private bool _pixelated;
	private bool _invert;
	private float _offsetX;
	private float _offsetY;
	private int _rotation;
	private bool _flipH;
	private bool _flipV;
	private float _blur;

	// Told after any value changed, by the user, by undo or by loading.
	public event Action Changed;

	// Off, the image is not used, as if there were none; the file and settings are kept.
	public bool Enabled { get => _enabled; set => Set(ref _enabled, value); }
	private bool _enabled = true;

	public TextureStyle()
	{
		Sheet.Changed += () => Changed?.Invoke();
		Slice.Changed += () => Changed?.Invoke();
	}

	// While Sliced, the picture is drawn as a 9-slice that fills the box, as Slice says:
	// fit, tiling, scale, offset and scrolling then play no part.
	public bool Sliced { get => _sliced; set => Set(ref _sliced, value); }
	private bool _sliced;
	public NineSliceStyle Slice { get; } = new();

	// The file, and how it is cut and plays if it is a sprite sheet or GIF. Its filtering is
	// not used: Pixelated is ours.
	public SpriteSheet Sheet { get; } = new();

	// A plain file name in the images folder, or empty for none.
	public string FileName { get => Sheet.FileName; set => Sheet.FileName = value; }

	// Without tiling: Stretch fits the box exactly, Fill covers it, cropping, keeping proportions.
	public int Fit { get => _fit; set => Set(ref _fit, Math.Clamp(value, Stretch, Fill)); }
	public bool TileHorizontally { get => _tileH; set => Set(ref _tileH, value); }
	public bool TileVertically { get => _tileV; set => Set(ref _tileV, value); }
	public bool Tiling => _tileH || _tileV;

	// Of the picture's own size. Only while tiling: otherwise Fit decides.
	public float Scale { get => _scale; set => Set(ref _scale, Mathf.Clamp(value, MinScale, MaxScale)); }

	// Moves the image from where it would be, in pixels of the image itself (so scaling
	// moves it along): right and down are positive. Up to one image either way.
	public float OffsetX { get => _offsetX; set => Set(ref _offsetX, Mathf.Clamp(value, -MaxOffset, MaxOffset)); }
	public float OffsetY { get => _offsetY; set => Set(ref _offsetY, Mathf.Clamp(value, -MaxOffset, MaxOffset)); }
	public Vector2 Offset => new(_offsetX, _offsetY);

	// The size of the image loaded, in pixels, which the offset's limits follow. Zero without
	// one. Set by the surface that draws it; not saved, and no change.
	public Vector2 ImageSize { get; set; }

	// A frame of the sprite sheet or GIF to hold still on, or -1 to play it. For a widget that
	// picks the frame itself, such as open or closed eyes. Not saved, and no change: the
	// layer follows it each frame.
	public int PinnedFrame { get; set; } = -1;

	// How many windows with these settings are open, which is when guides show. Kept by
	// TextureWindow; not saved, and no change.
	public int SettingsOpen { get; set; }

	// In pixels per second, along the direction in degrees: 0 is rightward, 90 downward.
	public float ScrollSpeed { get => _scrollSpeed; set => Set(ref _scrollSpeed, Mathf.Clamp(value, 0, MaxScrollSpeed)); }
	public float ScrollDirection { get => _scrollDirection; set => Set(ref _scrollDirection, Mathf.PosMod(value, 360)); }

	// The way it scrolls as a unit vector. A side that is only a rounding error is exactly 0,
	// so it doesn't scroll at all.
	public Vector2 ScrollVector
	{
		get
		{
			float angle = Mathf.DegToRad(_scrollDirection);
			var run = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
			return new Vector2(Mathf.Abs(run.X) < 1e-3f ? 0 : run.X, Mathf.Abs(run.Y) < 1e-3f ? 0 : run.Y);
		}
	}

	// The picture is drawn as if its file were turned clockwise, then mirrored. In degrees:
	// 0, 90, 180 or 270.
	public int Rotation { get => _rotation; set => Set(ref _rotation, Mathf.PosMod(value / 90, 4) * 90); }
	public bool FlipHorizontally { get => _flipH; set => Set(ref _flipH, value); }
	public bool FlipVertically { get => _flipV; set => Set(ref _flipV, value); }

	// The size of a picture of this size once turned.
	public Vector2 Turned(Vector2 size) => _rotation % 180 == 0 ? size : new Vector2(size.Y, size.X);

	// Only for a mask: cuts where the image is see-through, instead of where it is opaque.
	public bool Invert { get => _invert; set => Set(ref _invert, value); }

	// Hard-edged pixels when scaled, instead of smoothed ones.
	public bool Pixelated { get => _pixelated; set => Set(ref _pixelated, value); }

	// Makes the picture hazy: a radius in pixels of the file, 0 for sharp.
	public float Blur { get => _blur; set => Set(ref _blur, Mathf.Clamp(value, 0, MaxBlur)); }

	// Colours the picture with the surface's colours, which are white otherwise.
	public bool Tint { get => _tint; set => Set(ref _tint, value); }

	// Values missing from the file keep what is already here. The file is saved as
	// "{prefix}_image", which LayoutCleanup knows, with the animation after it, and the
	// 9-slice under "{prefix}_slice". imageKey and slicePrefix are for a widget that saved
	// them under other keys.
	public void Load(ConfigFile file, string section, string prefix, string imageKey = null,
		string slicePrefix = null)
	{
		Enabled = file.GetValue(section, $"{prefix}_enabled", Enabled).AsBool();
		Sheet.LoadAnimation(file, section, imageKey ?? $"{prefix}_image");
		Sliced = file.GetValue(section, $"{prefix}_nine_slice", Sliced).AsBool();
		Slice.Load(file, section, slicePrefix ?? $"{prefix}_slice");
		Fit = file.GetValue(section, $"{prefix}_fit", Fit).AsInt32();
		TileHorizontally = file.GetValue(section, $"{prefix}_tile_h", TileHorizontally).AsBool();
		TileVertically = file.GetValue(section, $"{prefix}_tile_v", TileVertically).AsBool();
		Scale = file.GetValue(section, $"{prefix}_scale", Scale).AsSingle();
		ScrollSpeed = file.GetValue(section, $"{prefix}_scroll_speed", ScrollSpeed).AsSingle();
		ScrollDirection = file.GetValue(section, $"{prefix}_scroll_direction", ScrollDirection).AsSingle();
		Tint = file.GetValue(section, $"{prefix}_tint", Tint).AsBool();
		Pixelated = file.GetValue(section, $"{prefix}_pixelated", Pixelated).AsBool();
		Invert = file.GetValue(section, $"{prefix}_invert", Invert).AsBool();
		OffsetX = file.GetValue(section, $"{prefix}_offset_x", OffsetX).AsSingle();
		OffsetY = file.GetValue(section, $"{prefix}_offset_y", OffsetY).AsSingle();
		Rotation = file.GetValue(section, $"{prefix}_rotation", Rotation).AsInt32();
		FlipHorizontally = file.GetValue(section, $"{prefix}_flip_h", FlipHorizontally).AsBool();
		FlipVertically = file.GetValue(section, $"{prefix}_flip_v", FlipVertically).AsBool();
		Blur = file.GetValue(section, $"{prefix}_blur", Blur).AsSingle();
	}

	public void Save(ConfigFile file, string section, string prefix, string imageKey = null,
		string slicePrefix = null)
	{
		file.SetValue(section, $"{prefix}_enabled", Enabled);
		Sheet.SaveAnimation(file, section, imageKey ?? $"{prefix}_image");
		file.SetValue(section, $"{prefix}_nine_slice", Sliced);
		Slice.Save(file, section, slicePrefix ?? $"{prefix}_slice");
		file.SetValue(section, $"{prefix}_fit", Fit);
		file.SetValue(section, $"{prefix}_tile_h", TileHorizontally);
		file.SetValue(section, $"{prefix}_tile_v", TileVertically);
		file.SetValue(section, $"{prefix}_scale", Scale);
		file.SetValue(section, $"{prefix}_scroll_speed", ScrollSpeed);
		file.SetValue(section, $"{prefix}_scroll_direction", ScrollDirection);
		file.SetValue(section, $"{prefix}_tint", Tint);
		file.SetValue(section, $"{prefix}_pixelated", Pixelated);
		file.SetValue(section, $"{prefix}_invert", Invert);
		file.SetValue(section, $"{prefix}_offset_x", OffsetX);
		file.SetValue(section, $"{prefix}_offset_y", OffsetY);
		file.SetValue(section, $"{prefix}_rotation", Rotation);
		file.SetValue(section, $"{prefix}_flip_h", FlipHorizontally);
		file.SetValue(section, $"{prefix}_flip_v", FlipVertically);
		file.SetValue(section, $"{prefix}_blur", Blur);
	}

	private void Set<T>(ref T field, T value)
	{
		if (Equals(field, value))
			return;

		field = value;
		Changed?.Invoke();
	}
}
