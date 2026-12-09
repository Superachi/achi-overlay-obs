using System.Linq;
using System.Text;
using Godot;

// What the typewriter shows for letters it has not got to yet.
public enum Untyped { Hidden, RandomLetters, Binary }

// Draws every letter not yet typed as a changing random one, in the place of the real one,
// so the text is laid out as it will end up.
public partial class DecodeEffect : RichTextEffect
{
	// How long a made-up letter shows before the next one.
	private const double ChangeSeconds = 0.06;

	private readonly Rune[] _message;
	private readonly bool _binary;

	// Seconds since the message arrived.
	public double Age { get; set; }
	// How many letters of the message show as themselves.
	public int Typed { get; set; }

	// Godot needs a constructor without parameters.
	public DecodeEffect() { }

	public DecodeEffect(string message, bool binary)
	{
		_message = message.EnumerateRunes().ToArray();
		_binary = binary;
	}

	public override bool _ProcessCustomFX(CharFXTransform charFX)
	{
		int index = (int)charFX.RelativeIndex;
		// Spaces stay, so that the words keep their shape. A picture has no font, so no
		// letters to change: it stands in for itself (EmoteLetter).
		if (index >= _message.Length || !IsMadeUp(index) || !charFX.Font.IsValid)
			return true;

		long glyph = TextServerManager.GetPrimaryInterface()
			.FontGetGlyphIndex(charFX.Font, 1, MadeUp(index), 0);
		// 0 means the font has no such letter, as one only for emoji.
		if (glyph != 0)
			charFX.GlyphIndex = (uint)glyph;

		return true;
	}

	// Whether a made-up letter shows in this one's place, for now.
	public bool IsMadeUp(int index)
	{
		return index >= Typed && !Rune.IsWhiteSpace(_message[index]);
	}

	// Looks random, but stays the same until the next change.
	public char MadeUp(int index)
	{
		uint tick = (uint)(Age / ChangeSeconds);
		uint hash = unchecked(((uint)index * 2654435761u) ^ (tick * 40503u));
		// Stirred well: with less, the lowest bit, all that binary uses, changed only
		// about once a second.
		hash = unchecked(hash * 2246822519u);
		hash ^= hash >> 15;
		hash = unchecked(hash * 3266489917u);
		hash ^= hash >> 16;

		if (_binary)
			return (char)('0' + hash % 2);

		char first = Rune.IsUpper(_message[index]) ? 'A' : 'a';
		return (char)(first + hash % 26);
	}
}
