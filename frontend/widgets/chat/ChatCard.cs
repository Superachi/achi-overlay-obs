using Godot;

// Draws one message: a box with the name and role icon above the text. Looks are in theme.tres.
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

	// Godot needs a constructor without parameters.
	public ChatCard() { }

	public ChatCard(ChatMessage message)
	{
		ThemeTypeVariation = "ChatPanel";
		var rows = new VBoxContainer();
		AddChild(rows);

		_name.Text = message.Username;
		_name.AddThemeColorOverride("font_color", NameColor.For(message.Username, message.Color));
		rows.AddChild(_header);
		_header.AddChild(_name);
		_icon = new ChatRoleIcon(message.Role);
		_header.AddChild(_icon);

		// Added as plain text: what viewers type must not be read as BBCode.
		_text.AddText(message.Text);
		rows.AddChild(_text);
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
