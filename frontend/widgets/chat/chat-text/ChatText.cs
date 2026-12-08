using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

// A message's text, with the sender's name in front of it when the two go side by side.
// The message, not the name, can be typed out or decoded letter by letter, and bob.
// The name and highlighted words each have letter animations of their own.
public partial class ChatText : RichTextLabel
{
	// Read as it is now, for the highlights.
	private readonly ChatStyle _style;
	// Types the message, not the name.
	private readonly Typewriter _typewriter;
	private double _age;
	// The name and the highlighted words each have their own.
	private readonly LetterEffectSet _nameEffects;
	private readonly LetterEffectSet _wordEffects;

	// Godot needs a constructor without parameters.
	public ChatText() { }

	public ChatText(ChatStyle style, Action<int, int> lettersTyped)
	{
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
		_nameEffects = new LetterEffectSet(style.NameLetters);
		_wordEffects = new LetterEffectSet(style.WordLetters);
		_typewriter = new Typewriter(this, style.Typewriter, lettersTyped);
	}

	// Whether the message has been typed.
	public bool IsTyped => _typewriter.IsTyped;

	public override void _Process(double delta)
	{
		_age += delta;
		_nameEffects.Age = _age;
		_wordEffects.Age = _age;
		_typewriter.Advance(delta);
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

		if (name is not null)
		{
			PushFont(nameFont, nameSize);
			PushColor(nameColor);
			// Its own, as the label's outline is the message's. 0 is none.
			PushOutlineSize(_style.NameText.OutlineShown);
			PushOutlineColor(_style.NameText.Faded(_style.NameText.OutlineColour));
			_nameEffects.Push(this, name.EnumerateRunes().Count(), nameSize);
			AddText(name);
			_nameEffects.Pop(this);
			Pop();
			Pop();
			Pop();
			Pop();
			AddText(" ");
		}

		_typewriter.Push(shown, Sources(parts));
		int longest = LongestHighlight(parts);
		foreach ((string piece, EmotePicture picture) in parts)
		{
			if (picture is null)
				AddHighlighted(piece, longest);
			else
				AddEmote(picture);
		}

		_typewriter.Pop();
		ShowEmotes();
	}

	// In letters, as the animations need one length for all the words they move.
	private int LongestHighlight(List<(string Text, EmotePicture Picture)> parts)
	{
		return parts.Where(part => part.Picture is null)
			.SelectMany(part => HighlightRules.Split(part.Text, _style.ActiveHighlightWords))
			.Where(piece => piece.Highlighted)
			.Select(piece => piece.Text.EnumerateRunes().Count())
			.DefaultIfEmpty(0)
			.Max();
	}

	private void AddHighlighted(string text, int longest)
	{
		string words = _style.ActiveHighlightWords;
		foreach ((string piece, bool highlighted) in HighlightRules.Split(text, words))
		{
			if (!highlighted)
			{
				AddText(piece);
				continue;
			}

			PushColor(_style.MessageText.Faded(_style.HighlightColor));
			// Only the moving words get the smooth font: the rest keeps its own look.
			bool smooth = _wordEffects.Smooth;
			if (smooth)
				PushFont(_style.MessageText.CreateFont(true), _style.MessageText.Size);
			_wordEffects.Push(this, longest, _style.MessageText.Size);
			AddText(piece);
			_wordEffects.Pop(this);
			if (smooth)
				Pop();
			Pop();
		}
	}
}
