using System;
using Godot;

// Everything that makes a rectangle look as it does (issue #43): a plain colour or an image
// as the fill, corners, outline, gradient, and a mask image. Hold one in any widget with
// a box and give it to a Surface; RectangleRows and RectangleWindow are its settings.
//
// A Godot object, so the edit history can change its properties by name. Each mode keeps
// its own values while the other is on: Colours (and the corners, which both modes use)
// for a plain colour, Tint for the colours over an image.
public partial class RectangleStyle : RefCounted
{
	public const int ColourFill = 0;
	public const int TextureFill = 1;

	private int _fill = ColourFill;

	// Told after any value of any part changed, by the user, by undo or by loading.
	public event Action Changed;

	public RectangleStyle() : this(null) { }

	// colours is what a new rectangle looks like in colour mode, such as a clock's black box.
	public RectangleStyle(SurfaceStyle colours)
	{
		Colours = colours ?? new SurfaceStyle();
		// White, so the tint starts as no tint.
		Tint = NewTint();
		Colours.Changed += Forward;
		Tint.Changed += Forward;
		Picture.Changed += Forward;
		Mask.Changed += Forward;
	}

	// What the tint (and reset) starts as.
	public static SurfaceStyle NewTint() => new() { Color = Colors.White, EndColor = Colors.White };

	// The colour fill, outline and gradient, and the corners in both modes.
	public SurfaceStyle Colours { get; }
	// With an image: the colours it is multiplied with, and its gradient mask.
	public SurfaceStyle Tint { get; }
	// The image that fills the box, in texture mode.
	public TextureStyle Picture { get; } = new();
	// An image that cuts the box into its shape, in both modes. No file is no cut.
	public TextureStyle Mask { get; } = new();

	// ColourFill or TextureFill.
	public int Fill { get => _fill; set => Set(ref _fill, Math.Clamp(value, ColourFill, TextureFill)); }
	public bool Textured => _fill == TextureFill;

	// Values missing from the file keep what is already here. The keys of the colours are
	// those of a SurfaceStyle with this prefix, so a box that was one keeps its looks.
	public void Load(ConfigFile file, string section, string prefix)
	{
		Fill = file.GetValue(section, $"{prefix}_fill", Fill).AsInt32();
		Colours.Load(file, section, prefix);
		Tint.Load(file, section, $"{prefix}_tint");
		Picture.Load(file, section, $"{prefix}_texture");
		Mask.Load(file, section, $"{prefix}_mask");
	}

	public void Save(ConfigFile file, string section, string prefix)
	{
		file.SetValue(section, $"{prefix}_fill", Fill);
		Colours.Save(file, section, prefix);
		Tint.Save(file, section, $"{prefix}_tint");
		Picture.Save(file, section, $"{prefix}_texture");
		Mask.Save(file, section, $"{prefix}_mask");
	}

	private void Forward() => Changed?.Invoke();

	private void Set<T>(ref T field, T value)
	{
		if (Equals(field, value))
			return;

		field = value;
		Changed?.Invoke();
	}
}
