using Godot;

// Draws one message: a box with the name and role icon above the text. Looks are in theme.tres,
// except for the colours in ChatStyle.
public partial class ChatCard : PanelContainer
{
	private readonly HBoxContainer _header = new();
	private readonly ChatRoleIcon _icon;
	private readonly Label _name = new()
	{
		ThemeTypeVariation = "ChatName",
		// Fills the row, which keeps the icon against the edge.
		SizeFlagsHorizontal = SizeFlags.ExpandFill,
		Uppercase = true,
		// A long name is cut off instead of making the box wider than the widget.
		TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis
	};
	private readonly RichTextLabel _text = new()
	{
		ThemeTypeVariation = "ChatText",
		FitContent = true,
		ScrollActive = false
	};

	private readonly ChatStyle _style;
	private readonly ChatMessage _message;
	// The theme's box, copied so that this card can colour it.
	private StyleBoxFlat _box;

	// Godot needs a constructor without parameters.
	public ChatCard() { }

	public ChatCard(ChatMessage message, ChatStyle style)
	{
		_message = message;
		_style = style;
		ThemeTypeVariation = "ChatPanel";
		var rows = new VBoxContainer();
		AddChild(rows);

		_name.Text = message.Username;
		rows.AddChild(_header);
		_header.AddChild(_name);
		_icon = new ChatRoleIcon(message.Role);
		_header.AddChild(_icon);

		// Added as plain text: what viewers type must not be read as BBCode.
		_text.AddText(message.Text);
		rows.AddChild(_text);
	}

	// The theme's box is only known once in the tree.
	public override void _Ready()
	{
		_box = (StyleBoxFlat)GetThemeStylebox("panel").Duplicate();
		AddThemeStyleboxOverride("panel", _box);
		ShowColors();
	}

	// Cards on screen follow the settings.
	public override void _Process(double delta)
	{
		if (_box.BgColor != BoxColor())
			ShowColors();
	}

	private Color BoxColor()
	{
		return new Color(_style.CardColor, 1 - _style.CardTransparency);
	}

	// The name's colour depends on the box, to stay readable.
	private void ShowColors()
	{
		_box.BgColor = BoxColor();
		_name.AddThemeColorOverride("font_color",
			NameColor.For(_message.Username, _message.Color, _style.CardColor));
	}

	// Text is never mirrored: flipping aligns it to the right and moves the icon left.
	public bool AlignRight
	{
		set
		{
			HorizontalAlignment alignment = value ? HorizontalAlignment.Right : HorizontalAlignment.Left;
			_name.HorizontalAlignment = alignment;
			_text.HorizontalAlignment = alignment;
			_header.MoveChild(_icon, value ? 0 : 1);
		}
	}
}
