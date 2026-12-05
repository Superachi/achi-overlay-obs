using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Godot;

// A message's text, with the sender's name in front of it when the two go side by side.
// The message, not the name, can be typed out or decoded letter by letter, and bob.
public partial class ChatText : RichTextLabel
{
	// Letters a second, or 0 to show them all at once. As when the message arrived.
	// Read as it is now, for the highlights.
	private readonly ChatStyle _style;
	private readonly float _typeSpeed;
	private readonly Untyped _untyped;
	// Null unless letters not yet typed show as made-up ones.
	private DecodeEffect _decode;
	// Null without bobbing.
	private readonly BobEffect _bob;
	private double _age;
	// Told as the typewriter gets to letters, at most once a frame: how many it had
	// got to before, and has now. Spaces don't count.
	private readonly Action<int, int> _lettersTyped;
	private int _letterCount;
	private Rune[] _letters = [];
	// How many of them, spaces too, it has got to.
	private int _typed;
	// How many characters come before the message.
	private int _start;

	// Godot needs a constructor without parameters.
	public ChatText() { }

	public ChatText(ChatStyle style, Action<int, int> lettersTyped)
	{
		_lettersTyped = lettersTyped;
		ThemeTypeVariation = "ChatText";
		FitContent = true;
		// Or an outline is cut off at the edges.
		ClipContents = false;
		ScrollActive = false;
		SizeFlagsHorizontal = SizeFlags.ExpandFill;
		// Laid out whole from the start, so typing doesn't change the height.
		VisibleCharactersBehavior = TextServer.VisibleCharactersBehavior.CharsAfterShaping;

		// Emotes are shown smaller than they are.
		TextureFilter = TextureFilterEnum.LinearWithMipmaps;

		_style = style;
		_typeSpeed = style.TypewriterSpeed;
		_untyped = (Untyped)style.TypewriterUntyped;
		if (style.BobHeight > 0)
		{
			// With the typewriter, each letter hops as it appears.
			double delay = _typeSpeed > 0 ? 1 / _typeSpeed : style.BobDelay;
			_bob = new BobEffect
			{
				Height = style.BobHeight,
				Delay = delay,
				HopSeconds = 1 / style.BobSpeed
			};
		}
	}

	public override void _Process(double delta)
	{
		_age += delta;
		if (_bob is not null)
			_bob.Age = _age;
		if (_decode is not null)
			_decode.Age = _age;

		Type();
		ShowEmotes();
	}

	// Added as plain text: what viewers type must not be read as BBCode.
	// Emotes whose picture is not there stay words, as all do with "emotes" empty.
	// A null name leaves the name out. Only call once in the tree.
	public void ShowMessage(string text, IReadOnlyList<EmoteRange> emotes, string name = null,
		Color nameColor = default, Font nameFont = null, int nameSize = 0)
	{
		Clear();
		var parts = Parts(text, emotes);
		// The message as shown, with one character for each picture.
		string shown = string.Concat(parts.Select(part => part.Picture is null
			? part.Text : Picture.ToString()));
		_letters = shown.EnumerateRunes().ToArray();

		if (name is not null)
		{
			PushFont(nameFont, nameSize);
			PushColor(nameColor);
			// Its own, as the label's outline is the message's. 0 is none.
			PushOutlineSize(_style.NameOutline.Shown);
			PushOutlineColor(ChatOutline.Color);
			AddText(name);
			Pop();
			Pop();
			Pop();
			Pop();
			AddText(" ");
		}

		_start = GetTotalCharacterCount();
		if (_bob is not null)
			PushCustomfx(_bob, []);
		if (_typeSpeed > 0 && _untyped != Untyped.Hidden)
		{
			_decode = new DecodeEffect(shown, _untyped == Untyped.Binary) { Age = _age };
			PushCustomfx(_decode, []);
		}

		foreach ((string piece, EmotePicture picture) in parts)
		{
			if (picture is null)
				AddHighlighted(piece);
			else
				AddEmote(picture);
		}

		if (_decode is not null)
			Pop();
		if (_bob is not null)
			Pop();

		// At once, so the whole text never shows first.
		Type();
		ShowEmotes();
	}

	private void AddHighlighted(string text)
	{
		string words = _style.ActiveHighlightWords;
		foreach ((string piece, bool highlighted) in HighlightRules.Split(text, words))
		{
			if (highlighted)
				PushColor(_style.HighlightColor);

			AddText(piece);
			if (highlighted)
				Pop();
		}
	}

	// Shows as much of the message as has been typed by now. -1 is everything.
	private void Type()
	{
		if (_typeSpeed <= 0)
			return;

		int typed = (int)(_age * _typeSpeed);
		Report(typed);
		// Decoding shows the whole text, and tells the effect how far it is.
		if (_decode is not null)
		{
			_decode.Typed = typed;
			return;
		}

		int shown = _start + typed;
		VisibleCharacters = shown < GetTotalCharacterCount() ? shown : -1;
	}

	private void Report(int typed)
	{
		int reached = Math.Min(typed, _letters.Length);
		int before = _letterCount;
		for (; _typed < reached; _typed++)
		{
			if (!Rune.IsWhiteSpace(_letters[_typed]))
				_letterCount++;
		}

		if (_letterCount > before)
			_lettersTyped(before, _letterCount);
	}
}
