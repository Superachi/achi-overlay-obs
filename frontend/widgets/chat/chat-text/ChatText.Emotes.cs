using System.Collections.Generic;
using System.Linq;
using Godot;

// The emotes in a message's text, shown as pictures (issue #27).
public partial class ChatText
{
	// The pictures now in the text, and which letter of the message each one is.
	private readonly List<(EmoteLetter Letter, int Index)> _emotes = new();
	// Whether an emote was last drawn away from how it belongs.
	private bool _emotesMoved;

	// Stands for a picture in the message as shown: Unicode's "object" character. A char,
	// so that its ToString gives that one character.
	public const char Picture = '￼';

	// The message cut into text and pictures. A picture's Text is not used.
	private List<(string Text, EmotePicture Picture)> Parts(string text,
		IReadOnlyList<EmoteRange> emotes)
	{
		_emotes.Clear();
		var parts = new List<(string Text, EmotePicture Picture)>();
		foreach ((string piece, EmoteRange emote) in EmoteRange.Split(text, emotes))
		{
			EmotePicture picture = emote is null ? null : EmoteCache.Get(emote);
			parts.Add((piece, picture));
		}

		return parts;
	}

	// For each letter as shown, where it is in the message as sent. A picture is one
	// letter, at the start of its word.
	private static int[] Sources(List<(string Text, EmotePicture Picture)> parts)
	{
		var sources = new List<int>();
		int at = 0;
		foreach ((string text, EmotePicture picture) in parts)
		{
			int length = text.EnumerateRunes().Count();
			sources.AddRange(Enumerable.Range(at, picture is null ? length : 1));
			at += length;
		}

		return sources.ToArray();
	}

	// As tall as a line of the text. Only call from ShowMessage, in the order of the text.
	private void AddEmote(EmotePicture picture)
	{
		Font font = GetThemeFont("normal_font");
		int size = GetThemeFontSize("normal_font_size");
		int height = Mathf.RoundToInt(font.GetHeight(size));
		var letter = new EmoteLetter(picture)
		{
			Font = font,
			FontSize = size,
			// Solid: how see-through it is comes with the picture, below.
			Color = new Color(GetThemeColor("default_color"), 1),
			OutlineSize = GetThemeConstant("outline_size"),
			OutlineColor = new Color(GetThemeColor("font_outline_color"), 1),
		};

		// Its place in the message, as the effects count it.
		int index = _typewriter.NextIndex;
		_emotes.Add((letter, index));
		var tint = new Color(1, 1, 1, 1 - _style.MessageText.Transparency);
		AddImage(letter, Mathf.RoundToInt(height * picture.Aspect), height, tint);
	}

	// Moves the emotes on: their animation, and what the effects do to them.
	private void ShowEmotes()
	{
		bool moved = false;
		foreach ((EmoteLetter letter, int index) in _emotes)
		{
			letter.Animate();
			letter.Offset = _typewriter.OffsetOf(index);
			letter.Standing = _typewriter.StandingFor(index);
			moved |= letter.Offset != Vector2.Zero || letter.Standing != '\0';
		}

		// Also the once after, to draw them back in place.
		if (moved || _emotesMoved)
			QueueRedraw();
		_emotesMoved = moved;
	}
}
