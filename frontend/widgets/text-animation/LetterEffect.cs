using System.Collections.Generic;
using Godot;

// Base of the looping letter animations. An effect keeps its own time, as BobEffect does,
// so that setting the text again doesn't start it over. It reads its settings every
// frame, so changes show at once.
public abstract partial class LetterEffect : RichTextEffect
{
	// Where each following letter is, and the Age it got there.
	private readonly Dictionary<int, (Vector2 Spot, double Age)> _followed = new();

	// Seconds since the label appeared. Set by the label.
	public double Age { get; set; }
	// How many letters the text has. Set by the label.
	public int Count { get; set; }
	// The label's font size, to find the middle of a letter.
	public int FontSize { get; set; } = 16;

	// Back to the start, as in a new label.
	public void Restart()
	{
		Age = 0;
		ForgetFollowed();
	}

	public sealed override bool _ProcessCustomFX(CharFXTransform charFX)
	{
		Apply(charFX);
		return true;
	}

	// Changes the letter, if the effect is on. Add to Offset and Transform, never
	// replace them: the other effects have a say too.
	protected abstract void Apply(CharFXTransform charFX);

	// Turns the letter around its own middle, and scales it from there.
	protected void Transform(CharFXTransform charFX, float angle, float scale)
	{
		Vector2 advance = TextServerManager.GetPrimaryInterface()
			.FontGetGlyphAdvance(charFX.Font, FontSize, (long)charFX.GlyphIndex);
		// The letter is drawn from the left end of the baseline; its middle is above that.
		var middle = new Vector2(advance.X / 2, -FontSize * 0.3f);

		var turn = new Transform2D(angle, Vector2.One * scale, 0, Vector2.Zero);
		turn.Origin = middle - turn * middle;
		charFX.Transform *= turn;
	}

	// For soft follow: moves the letter part of the way to the target, `rate` setting how
	// eagerly, the same at any frame rate. A new one starts from its place. The outline
	// pass gets the same spot, as no time has passed since the letter's own.
	protected Vector2 Follow(int index, Vector2 target, double rate)
	{
		(Vector2 spot, double age) = _followed.GetValueOrDefault(index, (Vector2.Zero, Age));
		spot = spot.Lerp(target, (float)(1 - Mathf.Exp(-rate * (Age - age))));
		_followed[index] = (spot, Age);
		return spot;
	}

	// So that following starts afresh the next time.
	protected void ForgetFollowed()
	{
		_followed.Clear();
	}

	// A swing from -1 to 1 and back, for the letter at `index`: each one lags `delay` seconds
	// behind the one before. Speed is swings a second.
	protected double Phase(int index, double delay, double speed)
	{
		return Mathf.Sin(Mathf.Tau * speed * (Age - index * delay));
	}
}
