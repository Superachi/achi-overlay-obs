using System.Linq;
using Godot;

// The clock's box grows with its text, from the top left, and shrinks back.
public partial class ClockWidget
{
	// A new clock's size, and the smallest it gets.
	private static readonly Vector2 SmallestSize = new(200, 80);

	// What the size was last worked out for.
	private (string Time, int Style, bool Smooth) _sizedFor;

	private void FitText()
	{
		bool smooth = Letters.Any && Letters.Smooth;
		(string, int, bool) wanted = (_time.Value, Style.Signature(), smooth);
		if (_sizedFor == wanted)
			return;

		_sizedFor = wanted;
		Font font = Style.CreateFont(smooth);
		float Width(string text) =>
			font.GetStringSize(text, HorizontalAlignment.Left, -1, Style.Size).X;

		// Digits differ in width: every one counts as the widest, or the box would
		// twitch as the time goes by.
		char widest = "0123456789".MaxBy(digit => Width(digit.ToString()));
		string measured = new(_time.Value.Select(letter =>
			char.IsAsciiDigit(letter) ? widest : letter).ToArray());

		// With some room at the edges, which grows with the letters.
		var text = new Vector2(Width(measured) + Style.Size,
			font.GetHeight(Style.Size) + Style.Size * 0.25f);
		Size = SmallestSize.Max(text.Ceil());
		// Shrinking must not take a clock that hangs off the screen out of reach.
		if (IsInsideTree())
			Position = KeepOnScreen(Position);
	}
}
