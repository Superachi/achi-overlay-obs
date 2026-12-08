using System;
using System.Linq;
using System.Text;
using Godot;

// Types the text of a RichTextLabel out letter by letter, or decodes it, and makes the
// letters bob. Give it every frame's time with Advance, and wrap the part to type in Push
// and Pop each time the label is filled. The label needs VisibleCharactersBehavior
// CharsAfterShaping, or its layout changes while typing.
public class Typewriter
{
	private readonly RichTextLabel _label;
	// Letters a second, or 0 to show them all at once. These are as when we were made.
	private readonly float _speed;
	private readonly Untyped _untyped;
	// Null without bobbing.
	private readonly BobEffect _bob;
	// Null unless letters not yet typed show as made-up ones.
	private DecodeEffect _decode;
	// Told as we get to letters, at most once a frame: how many we had got to before,
	// and have now. Spaces don't count.
	private readonly Action<int, int> _lettersTyped;
	private double _age;
	// The text as shown, and as given to Push.
	private string _text = "";
	private Rune[] _letters = [];
	// For each letter as shown, where it is in the text as written.
	private int[] _sources = [];
	// How many of the letters, spaces too, it has got to.
	private int _typed;
	private int _letterCount;
	// How many characters come before the typed part.
	private int _start;

	public Typewriter(RichTextLabel label, TypewriterStyle style, Action<int, int> lettersTyped)
	{
		_label = label;
		_lettersTyped = lettersTyped;
		_speed = style.Speed;
		_untyped = (Untyped)style.UntypedLetters;
		if (style.BobHeight > 0)
		{
			// While typing, each letter hops as it appears.
			double delay = _speed > 0 ? 1 / _speed : style.BobDelay;
			_bob = new BobEffect
			{
				Height = style.BobHeight,
				Delay = delay,
				HopSeconds = 1 / style.BobSpeed
			};
		}
	}

	// Whether every letter has been typed.
	public bool IsTyped => _speed <= 0 || _typed >= _letters.Length;

	// Which letter of the typed part comes next while filling the label.
	public int NextIndex => _label.GetTotalCharacterCount() - _start;

	// What the effects do to a letter that is not text, such as a picture: where it is from
	// its place, and the made-up letter standing in for it, or '\0'.
	public Vector2 OffsetOf(int index) => _bob?.OffsetOf(index) ?? Vector2.Zero;

	public char StandingFor(int index) =>
		_decode is not null && _decode.IsMadeUp(index) ? _decode.MadeUp(index) : '\0';

	// Before adding the text, which is given as it will show. "sources" says where each of
	// its letters is in the text as written, for a text that can be shown in more than one
	// way, such as words turning into pictures: typing goes on from the same place.
	public void Push(string text, int[] sources = null)
	{
		_text = text;
		_letters = text.EnumerateRunes().ToArray();
		KeepPlace(sources ?? Enumerable.Range(0, _letters.Length).ToArray());
		CountTypedLetters();
		_start = _label.GetTotalCharacterCount();

		if (_bob is not null)
			_label.PushCustomfx(_bob, []);
		_decode = null;
		if (_speed > 0 && _untyped != Untyped.Hidden)
		{
			_decode = new DecodeEffect(_text, _untyped == Untyped.Binary) { Age = _age };
			_label.PushCustomfx(_decode, []);
		}
	}

	// After adding it. Shows at once as far as typed, so the whole text never shows first.
	public void Pop()
	{
		if (_decode is not null)
			_label.Pop();
		if (_bob is not null)
			_label.Pop();

		Type();
	}

	public void Advance(double delta)
	{
		_age += delta;
		if (_bob is not null)
			_bob.Age = _age;
		if (_decode is not null)
			_decode.Age = _age;

		Type();
	}

	// A word that turns into a picture, or back, changes how many letters there are. A
	// picture whose word was partly typed counts as typed.
	private void KeepPlace(int[] sources)
	{
		int[] old = _sources;
		_sources = sources;
		if (_speed <= 0 || old.Length == 0 || old.SequenceEqual(sources))
			return;

		double place = _age * _speed;
		// Done stays done.
		if (place >= old.Length)
		{
			_age = Math.Max(_age, sources.Length / (double)_speed);
			_typed = sources.Length;
			return;
		}

		int next = old[(int)place];
		_typed = sources.Count(source => source < next);
		// With the part of the next letter's wait that has passed.
		_age = (_typed + place % 1) / _speed;
	}

	// After the letters have changed, so that no sound is repeated or left out.
	private void CountTypedLetters()
	{
		_typed = Math.Min(_typed, _letters.Length);
		_letterCount = _letters.Take(_typed).Count(letter => !Rune.IsWhiteSpace(letter));
	}

	// Shows as much of the text as has been typed by now. -1 is everything.
	private void Type()
	{
		if (_speed <= 0)
			return;

		int typed = (int)(_age * _speed);
		Report(typed);
		// Decoding shows the whole text, and tells the effect how far it is.
		if (_decode is not null)
		{
			_decode.Typed = typed;
			return;
		}

		int shown = _start + typed;
		_label.VisibleCharacters = shown < _label.GetTotalCharacterCount() ? shown : -1;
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
