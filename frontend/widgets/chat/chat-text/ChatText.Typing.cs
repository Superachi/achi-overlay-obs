using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Godot;

// The typewriter: how far it is, and telling about the letters it gets to.
public partial class ChatText
{
	// For each letter as shown, where it is in the message as sent. A picture is one
	// letter, at the start of its word.
	private int[] _sources = [];

	// Whether every letter has been typed.
	public bool IsTyped => _typeSpeed <= 0 || _typed >= _letters.Length;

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

	// A word that turns into a picture, or back, changes how many letters there are. The
	// typewriter goes on from the same place in the message. A picture whose word was
	// partly typed counts as typed.
	private void KeepTypingPlace(int[] sources)
	{
		int[] old = _sources;
		_sources = sources;
		if (_typeSpeed <= 0 || old.Length == 0 || old.SequenceEqual(sources))
			return;

		double place = _age * _typeSpeed;
		// Done stays done.
		if (place >= old.Length)
		{
			_age = Math.Max(_age, sources.Length / (double)_typeSpeed);
			_typed = sources.Length;
			return;
		}

		int next = old[(int)place];
		_typed = sources.Count(source => source < next);
		// With the part of the next letter's wait that has passed.
		_age = (_typed + place % 1) / _typeSpeed;
	}

	// After the letters have changed, so that no sound is repeated or left out.
	private void CountTypedLetters()
	{
		_typed = Math.Min(_typed, _letters.Length);
		_letterCount = _letters.Take(_typed).Count(letter => !Rune.IsWhiteSpace(letter));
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
