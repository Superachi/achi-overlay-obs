using Godot;

// All of one chat widget's own settings, which are saved in its section of the layout file.
// A Godot object, so the edit history can change its properties by name.
public partial class ChatStyle : RefCounted
{
	public const int MinMessages = 1;
	public const int MostMessages = 100;
	public const int DefaultMaxMessages = 20;

	// Beyond this many, or the widget's height, the oldest messages are removed.
	public int MaxMessages { get; set; } = DefaultMaxMessages;

	// The box around each message.
	public static readonly Color DefaultCardColor = Color.FromHtml("#1F1F21");
	public const float DefaultCardTransparency = 0.15f;
	public static readonly Color DefaultBackgroundColor = Colors.White;

	public Color CardColor { get; set; } = DefaultCardColor;
	public float CardTransparency { get; set; } = DefaultCardTransparency;

	// The name in front of the text instead of above it.
	public bool NameBeside { get; set; }
	public bool RoleIcon { get; set; } = true;

	// The box behind the messages, which these two leave alone. Transparency 1,
	// the default, is invisible. Dim 1 turns it black.
	public Color BackgroundColor { get; set; } = DefaultBackgroundColor;
	public float BackgroundTransparency { get; set; } = 1;
	public float BackgroundDim { get; set; }

	// A number from 0 to 1.
	private static float LoadFraction(ConfigFile file, string section, string key, float fallback)
	{
		return Mathf.Clamp(file.GetValue(section, key, fallback).AsSingle(), 0, 1);
	}

	// Values missing from the file keep what is already here.
	public void Load(ConfigFile file, string section)
	{
		int max = file.GetValue(section, "max_messages", MaxMessages).AsInt32();
		MaxMessages = Mathf.Clamp(max, MinMessages, MostMessages);

		CardColor = file.GetValue(section, "card_color", CardColor).AsColor();
		CardTransparency = LoadFraction(file, section, "card_transparency", CardTransparency);
		NameBeside = file.GetValue(section, "name_beside", NameBeside).AsBool();
		RoleIcon = file.GetValue(section, "role_icon", RoleIcon).AsBool();
		BackgroundColor = file.GetValue(section, "background_color", BackgroundColor).AsColor();
		BackgroundTransparency = LoadFraction(file, section, "background_transparency",
			BackgroundTransparency);
		BackgroundDim = LoadFraction(file, section, "background_dim", BackgroundDim);
	}

	public void Save(ConfigFile file, string section)
	{
		file.SetValue(section, "max_messages", MaxMessages);
		file.SetValue(section, "card_color", CardColor);
		file.SetValue(section, "card_transparency", CardTransparency);
		file.SetValue(section, "name_beside", NameBeside);
		file.SetValue(section, "role_icon", RoleIcon);
		file.SetValue(section, "background_color", BackgroundColor);
		file.SetValue(section, "background_transparency", BackgroundTransparency);
		file.SetValue(section, "background_dim", BackgroundDim);
	}
}
