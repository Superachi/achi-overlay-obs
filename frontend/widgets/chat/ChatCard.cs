using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

// Draws one message: a box with the name and role icon above the text, or the name
// beside it. Looks are in theme.tres, except for what is in ChatStyle.
public partial class ChatCard : PanelContainer
{
	// The name and icon, when the name is above.
	private readonly HBoxContainer _header = new();
	// The text, and the icon when the name is beside it.
	private readonly HBoxContainer _body = new();
	private readonly ChatRoleIcon _icon;
	private readonly Label _name = new()
	{
		ThemeTypeVariation = "ChatName",
		// Fills the row, which keeps the icon against the edge.
		SizeFlagsHorizontal = SizeFlags.ExpandFill,
		// A long name is cut off instead of making the box wider than the widget.
		TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis
	};
	private readonly ChatText _text;

	private readonly ChatStyle _style;
	private readonly ChatMessage _message;
	// The theme's box, copied so that this card can colour it.
	private StyleBoxFlat _box;
	// The settings as last shown.
	private (Color Box, bool NameBeside, bool RoleIcon,
		(int Size, bool Bold, bool Italic) Name, (int Size, bool Bold, bool Italic) Text,
		bool NameCaps, (string Words, Color Color) Highlights,
		(Color Text, float NameMix, bool OneName, Color Name) Colors,
		(int Name, int Text) Outlines, int Emotes) _shown;
	private bool _alignRight;

	// Godot needs a constructor without parameters.
	public ChatCard() { }

	public ChatCard(ChatMessage message, ChatStyle style, Action<int, int> lettersTyped)
	{
		_message = message;
		_style = style;
		_text = new ChatText(style, lettersTyped);
		ThemeTypeVariation = "ChatPanel";
		var rows = new VBoxContainer();
		AddChild(rows);

		_name.Text = message.Username;
		rows.AddChild(_header);
		_header.AddChild(_name);
		_icon = new ChatRoleIcon(message.Role);
		_header.AddChild(_icon);

		rows.AddChild(_body);
		_body.AddChild(_text);
	}

	// Text is never mirrored: flipping aligns it to the right and moves the icon left.
	public bool AlignRight
	{
		set
		{
			_alignRight = value;
			HorizontalAlignment alignment = value ? HorizontalAlignment.Right : HorizontalAlignment.Left;
			_name.HorizontalAlignment = alignment;
			_text.HorizontalAlignment = alignment;
			PlaceIcon();
		}
	}

	// The theme's box is only known once in the tree.
	public override void _Ready()
	{
		_box = (StyleBoxFlat)GetThemeStylebox("panel").Duplicate();
		AddThemeStyleboxOverride("panel", _box);
		ShowStyle();
	}

	// Cards on screen follow the settings.
	public override void _Process(double delta)
	{
		if (_shown != Wanted())
			ShowStyle();
	}

	private (Color, bool, bool, (int, bool, bool), (int, bool, bool), bool,
		(string, Color), (Color, float, bool, Color), (int, int), int) Wanted()
	{
		var box = new Color(_style.CardColor, 1 - _style.CardTransparency);
		return (box, _style.NameBeside, _style.RoleIcon,
			(_style.NameSize, _style.NameBold, _style.NameItalic),
			(_style.TextSize, _style.TextBold, _style.TextItalic), _style.NameCaps,
			(_style.ActiveHighlightWords, _style.HighlightColor),
			(_style.TextColor, _style.TextNameMix, _style.OneNameColor, _style.NameColor),
			(_style.NameOutline.Shown, _style.TextOutline.Shown),
			// A picture that arrives takes its word's place.
			Emotes().Count(emote => EmoteCache.Get(emote) is not null));
	}

	private void ShowStyle()
	{
		_shown = Wanted();
		_box.BgColor = _shown.Box;
		// A user's own colour depends on the box, to stay readable. One picked for
		// all names is used as it is.
		Color nameColor = _style.OneNameColor
			? _style.NameColor
			: NameColor.For(_message.Username, _message.Color, _style.CardColor);
		_name.AddThemeColorOverride("font_color", nameColor);
		_text.AddThemeColorOverride("default_color",
			_style.TextColor.Lerp(nameColor, _style.TextNameMix));

		Font nameFont = ChatFont.Create(_shown.Name.Bold, _shown.Name.Italic);
		_name.AddThemeFontOverride("font", nameFont);
		_name.AddThemeFontSizeOverride("font_size", _shown.Name.Size);
		_text.AddThemeFontOverride("normal_font", ChatFont.Create(_shown.Text.Bold, _shown.Text.Italic));
		_text.AddThemeFontSizeOverride("normal_font_size", _shown.Text.Size);

		ShowOutline(_name, _shown.Outlines.Name);
		ShowOutline(_text, _shown.Outlines.Text);

		_name.Uppercase = _shown.NameCaps;
		string name = _shown.NameCaps ? _message.Username.ToUpper() : _message.Username;

		_header.Visible = !_shown.NameBeside;
		if (_shown.NameBeside)
			_text.ShowMessage(_message.Text, Emotes(), name, nameColor, nameFont, _shown.Name.Size);
		else
			_text.ShowMessage(_message.Text, Emotes());

		_icon.Visible = _shown.RoleIcon && _message.Role != ChatRole.None;
		PlaceIcon();
	}

	// The emotes to show as pictures.
	private IReadOnlyList<EmoteRange> Emotes()
	{
		return _style.Emotes ? _message.Emotes : [];
	}

	// Label and RichTextLabel call these theme properties the same.
	private static void ShowOutline(Control label, int size)
	{
		label.AddThemeConstantOverride("outline_size", size);
		label.AddThemeColorOverride("font_outline_color", ChatOutline.Color);
	}

	// In the row that holds the name, at its end, or its start when aligned right.
	private void PlaceIcon()
	{
		HBoxContainer row = _style.NameBeside ? _body : _header;
		if (_icon.GetParent() != row)
		{
			_icon.GetParent().RemoveChild(_icon);
			row.AddChild(_icon);
		}

		// Beside a long text it stays at the top.
		_icon.SizeFlagsVertical = _style.NameBeside ? SizeFlags.ShrinkBegin : SizeFlags.ShrinkCenter;
		row.MoveChild(_icon, _alignRight ? 0 : 1);
	}
}
