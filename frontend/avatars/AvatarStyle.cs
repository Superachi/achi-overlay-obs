using Godot;

// How a widget shows avatars. A Godot object, so the edit history can change its
// properties by name. Saved under "avatar_*" in the widget's section.
public partial class AvatarStyle : RefCounted
{
	public const int MinSize = 16;
	public const int MaxSize = TwitchUsers.AvatarPixels;
	public const int DefaultSize = 64;
	public const int MaxSpacing = 40;
	public const int DefaultSpacing = 10;

	private int _side = (int)AccessorySide.Left;
	private int _size = DefaultSize;
	private int _spacing = DefaultSpacing;
	private float _roundness = 1;

	// Off to start with: avatars need a Twitch login.
	public bool Show { get; set; }

	// An AccessorySide: where the avatar is, compared to the name and text.
	public int Side
	{
		get => _side;
		set => _side = Mathf.Clamp(value, 0, (int)AccessorySide.NameRight);
	}

	// Pixels on a side.
	public int Size
	{
		get => _size;
		set => _size = Mathf.Clamp(value, MinSize, MaxSize);
	}

	// Pixels between the avatar and the text.
	public int Spacing
	{
		get => _spacing;
		set => _spacing = Mathf.Clamp(value, 0, MaxSpacing);
	}

	// 0 is square, 1 is a circle.
	public float Roundness
	{
		get => _roundness;
		set => _roundness = Mathf.Clamp(value, 0, 1);
	}

	// Values missing from the file keep what is already here.
	public void Load(ConfigFile file, string section)
	{
		Show = file.GetValue(section, "avatar_show", Show).AsBool();
		Side = file.GetValue(section, "avatar_side", Side).AsInt32();
		Size = file.GetValue(section, "avatar_size", Size).AsInt32();
		Spacing = file.GetValue(section, "avatar_spacing", Spacing).AsInt32();
		Roundness = file.GetValue(section, "avatar_roundness", Roundness).AsSingle();
	}

	public void Save(ConfigFile file, string section)
	{
		file.SetValue(section, "avatar_show", Show);
		file.SetValue(section, "avatar_side", Side);
		file.SetValue(section, "avatar_size", Size);
		file.SetValue(section, "avatar_spacing", Spacing);
		file.SetValue(section, "avatar_roundness", Roundness);
	}
}
