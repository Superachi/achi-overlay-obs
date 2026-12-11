using Godot;

// An alert box's own settings. A Godot object, so the edit history can change its
// properties by name.
public partial class AlertSettings : RefCounted
{
	public const float MinDuration = 0.5f;
	public const float MaxDuration = 60;
	public const float DefaultDuration = 5;
	public const int MinImageSize = 8;
	public const int MaxImageSize = 1080;
	public const int DefaultImageSize = 200;
	public const string DefaultText = "New alert!";

	private float _duration = DefaultDuration;
	private int _imageSize = DefaultImageSize;
	private int _imagePosition = (int)IconSide.Above;

	// Seconds an alert stays, not counting entering and leaving.
	public float Duration
	{
		get => _duration;
		set => _duration = Mathf.Clamp(value, MinDuration, MaxDuration);
	}

	// A plain file name in ImageContent.Folder, or empty for none.
	public string ImageFile { get; set; } = "";

	// In pixels, of the picture's longer side.
	public int ImageSize
	{
		get => _imageSize;
		set => _imageSize = Mathf.Clamp(value, MinImageSize, MaxImageSize);
	}

	// An IconSide: where the image is, compared to the text.
	public int ImagePosition
	{
		get => _imagePosition;
		set => _imagePosition = Mathf.Clamp(value, (int)IconSide.Left, (int)IconSide.Below);
	}

	public string Text { get; set; } = DefaultText;

	// How the letters move while an alert shows.
	public TextAnimation Letters { get; } = new();

	// Played as an alert starts.
	public SoundSettings Sound { get; } = new("alert_sound");

	public Motion ImageEnter { get; } = new("image_enter");
	public Motion ImageExit { get; } = new("image_exit");
	public Motion TextEnter { get; } = new("text_enter");
	public Motion TextExit { get; } = new("text_exit");

	private Motion[] Motions => [ImageEnter, ImageExit, TextEnter, TextExit];

	// Values missing from the file keep what is already here.
	public void Load(ConfigFile file, string section)
	{
		Duration = file.GetValue(section, "duration", Duration).AsSingle();
		ImageFile = file.GetValue(section, "alert_image", ImageFile).AsString();
		ImageSize = file.GetValue(section, "image_size", ImageSize).AsInt32();
		ImagePosition = file.GetValue(section, "image_position", ImagePosition).AsInt32();
		Text = file.GetValue(section, "text", Text).AsString();
		Letters.Load(file, section, "letters");
		Sound.Load(file, section);
		foreach (Motion motion in Motions)
			motion.Load(file, section);
	}

	public void Save(ConfigFile file, string section)
	{
		file.SetValue(section, "duration", Duration);
		// "*_image" is a key LayoutCleanup knows, or the copy would be removed as unused.
		file.SetValue(section, "alert_image", ImageFile);
		file.SetValue(section, "image_size", ImageSize);
		file.SetValue(section, "image_position", ImagePosition);
		file.SetValue(section, "text", Text);
		Letters.Save(file, section, "letters");
		Sound.Save(file, section);
		foreach (Motion motion in Motions)
			motion.Save(file, section);
	}
}
