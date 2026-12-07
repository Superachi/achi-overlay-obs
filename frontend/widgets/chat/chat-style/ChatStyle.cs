using Godot;

// All of one chat widget's own settings, which are saved in its section of the layout file
// (see ChatStyle.Files.cs). A Godot object, so the edit history can change its properties
// by name.
public partial class ChatStyle : RefCounted
{
	public const int MinMessages = 1;
	public const int MostMessages = 100;
	public const int DefaultMaxMessages = 20;

	// Beyond this many, or the widget's height, the oldest messages are removed.
	public int MaxMessages { get; set; } = DefaultMaxMessages;

	// The box around each message.
	public RectangleStyle Card { get; } = NewCard();

	public static RectangleStyle NewCard() =>
		new(new SurfaceStyle { Color = Color.FromHtml("#1F1F21"), StartTransparency = 0.15f, Radius = 4 });

	// An animated card image shows the same frame on every card, instead of each card
	// starting its own.
	public bool SyncAnimation { get; set; } = true;

	// Extra room inside each message's box, so its text clears a frame.
	public PaddingStyle CardPadding { get; } = new();

	// Each user's name colour is lightened or darkened to stand out. Off keeps it exact,
	// as with outlined names.
	public bool KeepNamesReadable { get; set; } = true;

	public static readonly Color DefaultNameContrast = Color.FromHtml("#1F1F21");

	// What a textured card's image is like, which names are made readable against.
	public Color NameContrast { get; set; } = DefaultNameContrast;
	// The colour names are drawn on, as far as readability goes.
	public Color NameBackdrop => Card.Textured ? NameContrast : Card.Colours.Color;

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

	// Names and messages each have their own. The name's colour is only used with
	// OneNameColor on.
	public TextStyle NameText { get; } = NewNameText();
	public TextStyle MessageText { get; } = NewMessageText();

	public static TextStyle NewNameText() => new(DefaultNameSize) { Bold = true };
	public static TextStyle NewMessageText() => new(DefaultTextSize) { Bold = true };

	// Looping animations, which only names and highlighted words have.
	public TextAnimation NameLetters { get; } = new();
	public TextAnimation WordLetters { get; } = new();

	// All capitals, or else as the user writes it.
	public bool NameCaps { get; set; } = true;
	// From the message's colour (0) to the colour of the sender's name (1).
	public float TextNameMix { get; set; }
	// The name style's colour for every name, instead of each user's own.
	public bool OneNameColor { get; set; }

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

	// The box behind the messages, which leaves the messages themselves alone.
	public RectangleStyle Background { get; } = NewBackground();

	// Invisible to start with.
	public static RectangleStyle NewBackground() =>
		new(new SurfaceStyle { Color = Colors.White, StartTransparency = 1 });
	// 1 turns that box black.
	public float BackgroundDim { get; set; }
}
