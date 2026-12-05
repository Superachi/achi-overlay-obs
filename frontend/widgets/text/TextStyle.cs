using System;
using Godot;

// How a piece of text looks: font, size, colour, outline and so on. A Godot object,
// so the edit history can change its properties by name. A widget with text keeps one
// (or several, each under its own prefix) and shows it with a StyledLabel.
public partial class TextStyle : RefCounted
{
	public const int MinSize = 8;
	public const int MaxSize = 300;
	public const int DefaultSize = 48;
	public const int MinOutline = 1;
	public const int MaxOutline = 16;
	public const int DefaultOutline = 6;

	private int _size;
	private float _transparency;
	private int _outlineThickness = DefaultOutline;

	// Godot needs a constructor without parameters.
	public TextStyle() : this(DefaultSize) { }

	// What size a new one has differs per widget.
	public TextStyle(int size)
	{
		Size = size;
		StartSize = Size;
	}

	// What reset goes back to.
	public int StartSize { get; }

	// The font as the font setting reads it. Changed through FontName.
	public StoredFile Font { get; } = new();

	// A plain file name in Fonts.Folder, or empty for the default font.
	public string FontName
	{
		get => Font.FileName;
		set => Font.FileName = value;
	}

	public int Size
	{
		get => _size;
		set => _size = Math.Clamp(value, MinSize, MaxSize);
	}

	public Color Colour { get; set; } = Colors.White;

	// 0 is solid, 1 is invisible.
	public float Transparency
	{
		get => _transparency;
		set => _transparency = Mathf.Clamp(value, 0, 1);
	}

	public bool Bold { get; set; }
	public bool Italic { get; set; }
	public bool Underline { get; set; }
	public bool Strikethrough { get; set; }

	public bool Outline { get; set; }
	public Color OutlineColour { get; set; } = Colors.Black;

	// Kept while the outline is off.
	public int OutlineThickness
	{
		get => _outlineThickness;
		set => _outlineThickness = Math.Clamp(value, MinOutline, MaxOutline);
	}

	// What Godot is to draw: 0 is no outline.
	public int OutlineShown => Outline ? OutlineThickness : 0;

	// A colour made as see-through as this text, for text that can't be faded by its
	// control's Modulate, such as one part of a label.
	public Color Faded(Color colour) => new(colour, colour.A * (1 - Transparency));

	// The font with bold and italic applied. The default font if none is set.
	// Smooth is for text whose letters move, see SmoothFont.
	public Font CreateFont(bool smooth = false)
	{
		Font font = Fonts.Get(FontName);
		return ChatFont.Create(Bold, Italic, smooth ? SmoothFont.Of(font) : font);
	}

	// Gives a Label or RichTextLabel this look, except underline and strikethrough,
	// which StyledLabel draws itself. Label and RichTextLabel call their theme
	// properties differently, so both names are set.
	public void Apply(Control control, bool smooth = false)
	{
		Font font = CreateFont(smooth);
		control.AddThemeFontOverride("font", font);
		control.AddThemeFontOverride("normal_font", font);
		control.AddThemeFontSizeOverride("font_size", Size);
		control.AddThemeFontSizeOverride("normal_font_size", Size);
		control.AddThemeColorOverride("font_color", Colour);
		control.AddThemeColorOverride("default_color", Colour);

		control.AddThemeConstantOverride("outline_size", OutlineShown);
		control.AddThemeColorOverride("font_outline_color", OutlineColour);
		control.Modulate = new Color(1, 1, 1, 1 - Transparency);
	}

	// Changes whenever the look does, to notice undo and redo.
	public int Signature()
	{
		var hash = new HashCode();
		hash.Add(FontName);
		hash.Add(Size);
		hash.Add(Colour);
		hash.Add(Transparency);
		hash.Add(Bold);
		hash.Add(Italic);
		hash.Add(Underline);
		hash.Add(Strikethrough);
		hash.Add(Outline);
		hash.Add(OutlineColour);
		hash.Add(OutlineThickness);
		return hash.ToHashCode();
	}

	// Every setting by property name, to copy this look onto another style.
	public (StringName Property, Variant Value)[] Values() => [
		(PropertyName.FontName, FontName),
		(PropertyName.Size, Size),
		(PropertyName.Colour, Colour),
		(PropertyName.Transparency, Transparency),
		(PropertyName.Bold, Bold),
		(PropertyName.Italic, Italic),
		(PropertyName.Underline, Underline),
		(PropertyName.Strikethrough, Strikethrough),
		(PropertyName.Outline, Outline),
		(PropertyName.OutlineColour, OutlineColour),
		(PropertyName.OutlineThickness, OutlineThickness),
	];

	// The keys in the layout file are prefix_font, prefix_size and so on.
	// Values missing from the file keep what is already here.
	public void Load(ConfigFile file, string section, string prefix)
	{
		FontName = file.GetValue(section, $"{prefix}_font", FontName).AsString();
		Size = file.GetValue(section, $"{prefix}_size", Size).AsInt32();
		Colour = file.GetValue(section, $"{prefix}_colour", Colour).AsColor();
		Transparency = file.GetValue(section, $"{prefix}_transparency", Transparency).AsSingle();
		Bold = file.GetValue(section, $"{prefix}_bold", Bold).AsBool();
		Italic = file.GetValue(section, $"{prefix}_italic", Italic).AsBool();
		Underline = file.GetValue(section, $"{prefix}_underline", Underline).AsBool();
		Strikethrough = file.GetValue(section, $"{prefix}_strikethrough", Strikethrough).AsBool();
		Outline = file.GetValue(section, $"{prefix}_outline", Outline).AsBool();
		OutlineColour = file.GetValue(section, $"{prefix}_outline_colour", OutlineColour).AsColor();
		OutlineThickness = file.GetValue(section, $"{prefix}_outline_thickness", OutlineThickness)
			.AsInt32();
	}

	public void Save(ConfigFile file, string section, string prefix)
	{
		file.SetValue(section, $"{prefix}_font", FontName);
		file.SetValue(section, $"{prefix}_size", Size);
		file.SetValue(section, $"{prefix}_colour", Colour);
		file.SetValue(section, $"{prefix}_transparency", Transparency);
		file.SetValue(section, $"{prefix}_bold", Bold);
		file.SetValue(section, $"{prefix}_italic", Italic);
		file.SetValue(section, $"{prefix}_underline", Underline);
		file.SetValue(section, $"{prefix}_strikethrough", Strikethrough);
		file.SetValue(section, $"{prefix}_outline", Outline);
		file.SetValue(section, $"{prefix}_outline_colour", OutlineColour);
		file.SetValue(section, $"{prefix}_outline_thickness", OutlineThickness);
	}
}
