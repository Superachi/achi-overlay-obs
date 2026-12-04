using Godot;

// The black outline of the names or of the message text. A Godot object, so the edit
// history can change its properties by name.
public partial class ChatOutline : RefCounted
{
	public const float MinSize = 1;
	public const float MaxSize = 16;
	public const float DefaultSize = 6;

	public static readonly Color Color = Colors.Black;

	public bool On { get; set; }
	// Godot's outline size. Kept while the outline is off.
	public float Size { get; set; } = DefaultSize;

	// What Godot is to draw: 0 is no outline.
	public int Shown => On ? Mathf.RoundToInt(Size) : 0;

	// Values missing from the file keep what is already here.
	public void Load(ConfigFile file, string section, string prefix)
	{
		On = file.GetValue(section, $"{prefix}_outline", On).AsBool();
		float size = file.GetValue(section, $"{prefix}_outline_size", Size).AsSingle();
		Size = Mathf.Clamp(size, MinSize, MaxSize);
	}

	public void Save(ConfigFile file, string section, string prefix)
	{
		file.SetValue(section, $"{prefix}_outline", On);
		file.SetValue(section, $"{prefix}_outline_size", Size);
	}
}
