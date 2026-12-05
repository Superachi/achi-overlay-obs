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

	public const float MaxTimeToLive = 600;

	// Seconds a message stays, or 0 for as long as there is room.
	public float TimeToLive { get; set; }
	// Older cards glide to their new place instead of being there at once.
	public bool SmoothScrolling { get; set; }
	// A leaving card stays where it is drawn while the others move.
	public bool LeavingStaysPut { get; set; }
	public Motion Enter { get; } = new("enter");
	public Motion Leave { get; } = new("leave");

	// The name in front of the text instead of above it.
	public bool NameBeside { get; set; }
	public bool RoleIcon { get; set; } = true;

	public const int MinFontSize = 8;
	public const int MaxFontSize = 72;
	public const int DefaultNameSize = 14;
	public const int DefaultTextSize = 20;

	public int NameSize { get; set; } = DefaultNameSize;
	public bool NameBold { get; set; } = true;
	public bool NameItalic { get; set; }
	// All capitals, or else as the user writes it.
	public bool NameCaps { get; set; } = true;
	public int TextSize { get; set; } = DefaultTextSize;
	public bool TextBold { get; set; } = true;
	public bool TextItalic { get; set; }

	public ChatOutline NameOutline { get; } = new();
	public ChatOutline TextOutline { get; } = new();

	public static readonly Color DefaultTextColor = Colors.White;
	public static readonly Color DefaultNameColor = Colors.White;

	public Color TextColor { get; set; } = DefaultTextColor;
	// From TextColor (0) to the colour of the sender's name (1).
	public float TextNameMix { get; set; }
	// NameColor for every name, instead of each user's own.
	public bool OneNameColor { get; set; }
	public Color NameColor { get; set; } = DefaultNameColor;

	public const float MaxTypewriterSpeed = 100;
	public const float MaxBobHeight = 20;
	public const float MaxBobDelay = 0.5f;
	public const float DefaultBobDelay = 0.04f;
	public const float MaxBobSpeed = 20;
	public const float DefaultBobSpeed = 4;

	// Letters a second, or 0 to show a message all at once.
	public float TypewriterSpeed { get; set; }
	// An Untyped.
	public int TypewriterUntyped { get; set; }
	// How many pixels each letter hops, or 0 for none, and the seconds between letters.
	public float BobHeight { get; set; }
	public float BobDelay { get; set; } = DefaultBobDelay;
	// A higher speed makes each hop shorter: at 1 it takes a second.
	public float BobSpeed { get; set; } = DefaultBobSpeed;

	// Emotes as pictures instead of words.
	public bool Emotes { get; set; } = true;

	public static readonly Color DefaultHighlightColor = Color.FromHtml("#FFD54A");

	// Words to colour in messages, separated by commas, and their colour.
	// Switched off, the words are kept.
	public bool HighlightsOn { get; set; } = true;
	public string ActiveHighlightWords => HighlightsOn ? HighlightWords : "";
	public string HighlightWords { get; set; } = "";
	public Color HighlightColor { get; set; } = DefaultHighlightColor;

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

	private static int LoadFontSize(ConfigFile file, string section, string key, int fallback)
	{
		return Mathf.Clamp(file.GetValue(section, key, fallback).AsInt32(), MinFontSize, MaxFontSize);
	}

	// Values missing from the file keep what is already here.
	public void Load(ConfigFile file, string section)
	{
		int max = file.GetValue(section, "max_messages", MaxMessages).AsInt32();
		MaxMessages = Mathf.Clamp(max, MinMessages, MostMessages);

		CardColor = file.GetValue(section, "card_color", CardColor).AsColor();
		CardTransparency = LoadFraction(file, section, "card_transparency", CardTransparency);
		float lifetime = file.GetValue(section, "time_to_live", TimeToLive).AsSingle();
		TimeToLive = Mathf.Clamp(lifetime, 0, MaxTimeToLive);
		SmoothScrolling = file.GetValue(section, "smooth_scrolling", SmoothScrolling).AsBool();
		LeavingStaysPut = file.GetValue(section, "leaving_stays_put", LeavingStaysPut).AsBool();
		Enter.Load(file, section);
		Leave.Load(file, section);
		OldChatMotion.Load(file, section, "enter", Enter);
		OldChatMotion.Load(file, section, "leave", Leave);
		NameBeside = file.GetValue(section, "name_beside", NameBeside).AsBool();
		RoleIcon = file.GetValue(section, "role_icon", RoleIcon).AsBool();
		NameSize = LoadFontSize(file, section, "name_size", NameSize);
		NameBold = file.GetValue(section, "name_bold", NameBold).AsBool();
		NameItalic = file.GetValue(section, "name_italic", NameItalic).AsBool();
		NameCaps = file.GetValue(section, "name_caps", NameCaps).AsBool();
		TextSize = LoadFontSize(file, section, "text_size", TextSize);
		TextBold = file.GetValue(section, "text_bold", TextBold).AsBool();
		TextItalic = file.GetValue(section, "text_italic", TextItalic).AsBool();
		NameOutline.Load(file, section, "name");
		TextOutline.Load(file, section, "text");
		TextColor = file.GetValue(section, "text_color", TextColor).AsColor();
		TextNameMix = LoadFraction(file, section, "text_name_mix", TextNameMix);
		OneNameColor = file.GetValue(section, "one_name_color", OneNameColor).AsBool();
		NameColor = file.GetValue(section, "name_color", NameColor).AsColor();
		float speed = file.GetValue(section, "typewriter_speed", TypewriterSpeed).AsSingle();
		TypewriterSpeed = Mathf.Clamp(speed, 0, MaxTypewriterSpeed);
		int untyped = file.GetValue(section, "typewriter_untyped", TypewriterUntyped).AsInt32();
		TypewriterUntyped = Mathf.Clamp(untyped, 0, (int)Untyped.Binary);
		float height = file.GetValue(section, "bob_height", BobHeight).AsSingle();
		BobHeight = Mathf.Clamp(height, 0, MaxBobHeight);
		float delay = file.GetValue(section, "bob_delay", BobDelay).AsSingle();
		BobDelay = Mathf.Clamp(delay, 0, MaxBobDelay);
		float hops = file.GetValue(section, "bob_speed", BobSpeed).AsSingle();
		BobSpeed = Mathf.Clamp(hops, 1, MaxBobSpeed);
		Emotes = file.GetValue(section, "emotes", Emotes).AsBool();
		HighlightsOn = file.GetValue(section, "highlights_on", HighlightsOn).AsBool();
		HighlightWords = file.GetValue(section, "highlight_words", HighlightWords).AsString();
		HighlightColor = file.GetValue(section, "highlight_color", HighlightColor).AsColor();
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
		file.SetValue(section, "time_to_live", TimeToLive);
		file.SetValue(section, "smooth_scrolling", SmoothScrolling);
		file.SetValue(section, "leaving_stays_put", LeavingStaysPut);
		Enter.Save(file, section);
		Leave.Save(file, section);
		OldChatMotion.Erase(file, section, "enter");
		OldChatMotion.Erase(file, section, "leave");
		file.SetValue(section, "name_beside", NameBeside);
		file.SetValue(section, "role_icon", RoleIcon);
		file.SetValue(section, "name_size", NameSize);
		file.SetValue(section, "name_bold", NameBold);
		file.SetValue(section, "name_italic", NameItalic);
		file.SetValue(section, "name_caps", NameCaps);
		file.SetValue(section, "text_size", TextSize);
		file.SetValue(section, "text_bold", TextBold);
		file.SetValue(section, "text_italic", TextItalic);
		NameOutline.Save(file, section, "name");
		TextOutline.Save(file, section, "text");
		file.SetValue(section, "text_color", TextColor);
		file.SetValue(section, "text_name_mix", TextNameMix);
		file.SetValue(section, "one_name_color", OneNameColor);
		file.SetValue(section, "name_color", NameColor);
		file.SetValue(section, "typewriter_speed", TypewriterSpeed);
		file.SetValue(section, "typewriter_untyped", TypewriterUntyped);
		file.SetValue(section, "bob_height", BobHeight);
		file.SetValue(section, "bob_delay", BobDelay);
		file.SetValue(section, "bob_speed", BobSpeed);
		file.SetValue(section, "emotes", Emotes);
		file.SetValue(section, "highlights_on", HighlightsOn);
		file.SetValue(section, "highlight_words", HighlightWords);
		file.SetValue(section, "highlight_color", HighlightColor);
		file.SetValue(section, "background_color", BackgroundColor);
		file.SetValue(section, "background_transparency", BackgroundTransparency);
		file.SetValue(section, "background_dim", BackgroundDim);
	}
}
