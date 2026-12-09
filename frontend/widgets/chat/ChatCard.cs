using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

// Draws one message: a box with the name and role icon above the text, or the name
// beside it. Looks are in theme.tres, except for what is in ChatStyle. The box is a
// Surface, and the space inside its edges a margin of its own, so the box fills us.
// The chat's card padding is a second margin around that one.
public partial class ChatCard : PanelContainer
{
	// The name and icon, when the name is above.
	private readonly HBoxContainer _header = new();
	// The text, and the icon when the name is beside it.
	private readonly HBoxContainer _body = new();
	private readonly ChatRoleIcon _icon;
	private readonly MarginContainer _padding = new();
	// The name and text, and an accessory beside them.
	private readonly BoxContainer _outer = new();
	private readonly Surface _box;
	private readonly ChatName _name;
	private readonly ChatText _text;

	private readonly ChatStyle _style;
	private readonly ChatMessage _message;
	// The settings as last shown.
	private (Color Box, bool NameBeside, bool RoleIcon, int NameText, int MessageText,
		bool NameCaps, (string Words, Color Color) Highlights,
		(float NameMix, bool OneName, bool Readable) Colors,(bool, bool, bool, bool) Letters, int Emotes,
		Vector4 Padding) _shown;
	private bool _alignRight;
	// Null without one.
	private Control _badge;
	// Null without one.
	private Control _accessory;
	// What the accessory was last placed by, or null before the first time.
	private (IconSide Side, int Spacing, bool AlignRight)? _placed;
	private (IconSide Side, int Spacing) _wanted = (IconSide.Left, 0);

	// Godot needs a constructor without parameters.
	public ChatCard() { }

	public ChatCard(ChatMessage message, ChatStyle style, Action<int, int> lettersTyped)
	{
		_message = message;
		_style = style;
		_text = new ChatText(style, lettersTyped);
		// Fills the row, which keeps the icon against the edge.
		_name = new ChatName(style) { SizeFlagsHorizontal = SizeFlags.ExpandFill };
		ThemeTypeVariation = "ChatPanel";
		_box = new Surface(style.Card) { InStep = style.SyncAnimation };
		AddChild(_box);
		var margin = new MarginContainer { ThemeTypeVariation = "ChatMargin" };
		AddChild(_padding);
		_padding.AddChild(margin);
		margin.AddChild(_outer);
		var rows = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
		_outer.AddChild(rows);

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
			_name.Alignment = alignment;
			_text.HorizontalAlignment = alignment;
			PlaceIcon();
			PlaceAccessory(_wanted.Side, _wanted.Spacing);
		}
	}

	// Something to show beside the name and text, such as a picture. Set once; position it
	// with PlaceAccessory.
	public Control Accessory
	{
		set
		{
			_accessory = value;
			_outer.AddChild(value);
			value.SizeFlagsHorizontal = SizeFlags.ShrinkCenter;
			value.SizeFlagsVertical = SizeFlags.ShrinkCenter;
			PlaceAccessory(_wanted.Side, _wanted.Spacing);
		}
	}

	// Where the accessory is, compared to the name and text, and the room between. Aligned
	// right swaps left and right, as the icon moves. Cheap enough to call every frame.
	public void PlaceAccessory(IconSide side, int spacing)
	{
		_wanted = (side, spacing);
		if (_accessory is null || _placed == (side, spacing, _alignRight))
			return;

		_placed = (side, spacing, _alignRight);
		if (_alignRight)
			side = side switch { IconSide.Left => IconSide.Right, IconSide.Right => IconSide.Left, _ => side };

		_outer.Vertical = side is IconSide.Above or IconSide.Below;
		_outer.MoveChild(_accessory, side is IconSide.Left or IconSide.Above ? 0 : -1);
		_outer.AddThemeConstantOverride("separation", spacing);
	}

	// Something more to show beside the role icon. Set once.
	public Control Badge
	{
		set
		{
			_badge = value;
			_header.AddChild(value);
			PlaceIcon();
		}
	}

	// False for a widget that draws the box itself, around the card.
	public bool BoxShown
	{
		set => _box.Visible = value;
	}

	// Whether the typewriter is done, if there is one. Only right once in the tree.
	public bool IsTyped => _text.IsTyped;

	// The theme is only known once in the tree.
	public override void _Ready()
	{
		ShowStyle();
	}

	// Cards on screen follow the settings.
	public override void _Process(double delta)
	{
		// Not part of the look: the box picks it up by itself.
		_box.InStep = _style.SyncAnimation;
		if (_shown != Wanted())
			ShowStyle();
	}

	private (Color, bool, bool, int, int, bool, (string, Color), (float, bool, bool), (bool, bool, bool, bool), int,
		Vector4) Wanted()
	{
		// A name's own colour is picked to be readable on this one.
		return (_style.NameBackdrop, _style.NameBeside, _style.RoleIcon,
			_style.NameText.Signature(), _style.MessageText.Signature(), _style.NameCaps,
			(_style.ActiveHighlightWords, _style.HighlightColor),
			(_style.TextNameMix, _style.OneNameColor, _style.KeepNamesReadable),
			(_style.NameLetters.Any, _style.NameLetters.Smooth,
				_style.WordLetters.Any, _style.WordLetters.Smooth),
			// A picture that arrives takes its word's place.
			Emotes().Count(emote => EmoteCache.Get(emote) is not null),
			_style.CardPadding.Sides);
	}

	private void ShowStyle()
	{
		_shown = Wanted();
		_padding.AddThemeConstantOverride("margin_left", (int)_shown.Padding.X);
		_padding.AddThemeConstantOverride("margin_top", (int)_shown.Padding.Y);
		_padding.AddThemeConstantOverride("margin_right", (int)_shown.Padding.Z);
		_padding.AddThemeConstantOverride("margin_bottom", (int)_shown.Padding.W);
		// A user's own colour depends on the box, to stay readable, unless that is switched
		// off. One picked for all names is used as it is.
		TextStyle nameText = _style.NameText;
		TextStyle messageText = _style.MessageText;
		Color nameColor = _style.OneNameColor
			? nameText.Colour
			: _style.KeepNamesReadable
				? NameColor.For(_message.Username, _message.Color, _style.NameBackdrop)
				: NameColor.Own(_message.Username, _message.Color);
		// Never smooth as a whole: ChatText gives the moving words their own font.
		ShowText(_text, messageText, messageText.Colour.Lerp(nameColor, _style.TextNameMix),
			smooth: false);

		string name = _shown.NameCaps ? _message.Username.ToUpper() : _message.Username;

		_name.ShowName(name, nameColor);
		_header.Visible = !_shown.NameBeside;
		if (_shown.NameBeside)
			_text.ShowMessage(_message.Text, Emotes(), name, nameText.Faded(nameColor),
				nameText.CreateFont(_style.NameLetters.Any && _style.NameLetters.Smooth),
				nameText.Size);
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

	// A TextStyle's look, in a colour of our choosing. See-through goes into the colours
	// instead of Modulate, as a name beside the text shares the text's label.
	public static void ShowText(Control label, TextStyle text, Color colour, bool smooth)
	{
		text.Apply(label, smooth);
		label.Modulate = Colors.White;
		label.AddThemeColorOverride("font_color", text.Faded(colour));
		label.AddThemeColorOverride("default_color", text.Faded(colour));
		label.AddThemeColorOverride("font_outline_color", text.Faded(text.OutlineColour));
	}

	// In the row that holds the name, at its end, or its start when aligned right. The
	// badge goes between the icon and the rest.
	private void PlaceIcon()
	{
		HBoxContainer row = _style.NameBeside ? _body : _header;
		MoveInto(row, _icon);
		row.MoveChild(_icon, _alignRight ? 0 : -1);
		if (_badge is null)
			return;

		MoveInto(row, _badge);
		row.MoveChild(_badge, 1);
	}

	private void MoveInto(HBoxContainer row, Control control)
	{
		if (control.GetParent() != row)
		{
			control.GetParent().RemoveChild(control);
			row.AddChild(control);
		}

		// Beside a long text it stays at the top.
		control.SizeFlagsVertical = _style.NameBeside ? SizeFlags.ShrinkBegin : SizeFlags.ShrinkCenter;
	}
}
