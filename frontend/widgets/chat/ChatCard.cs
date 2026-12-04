using Godot;

// Draws one message: a box with the name above the text. Looks are in theme.tres.
public partial class ChatCard : PanelContainer
{
	private readonly Label _name = new()
	{
		ThemeTypeVariation = "ChatName",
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
		rows.AddChild(_name);

		// Added as plain text: what viewers type must not be read as BBCode.
		_text.AddText(message.Text);
		rows.AddChild(_text);
	}

	// Text is never mirrored: flipping aligns it to the right instead.
	public bool AlignRight
	{
		set
		{
			HorizontalAlignment alignment = value ? HorizontalAlignment.Right : HorizontalAlignment.Left;
			_name.HorizontalAlignment = alignment;
			_text.HorizontalAlignment = alignment;
		}
	}
}
