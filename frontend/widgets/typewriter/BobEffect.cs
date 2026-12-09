using Godot;

// Makes each letter hop once, one after the other. It keeps its own time, so that showing
// the text again doesn't start it over.
public partial class BobEffect : RichTextEffect
{
	// Seconds since the message arrived.
	public double Age { get; set; }
	// In pixels.
	public float Height { get; set; }
	// Seconds from one letter's hop to the next one's.
	public double Delay { get; set; }
	// How long one hop takes.
	public double HopSeconds { get; set; }

	public override bool _ProcessCustomFX(CharFXTransform charFX)
	{
		// Added, as letter animations move the letters too.
		charFX.Offset += OffsetOf((int)charFX.RelativeIndex);
		return true;
	}

	// Where the letter at this place is now, from where it belongs.
	public Vector2 OffsetOf(int index)
	{
		double since = Age - index * Delay;
		if (since <= 0 || since >= HopSeconds)
			return Vector2.Zero;

		float up = Height * (float)Mathf.Sin(Mathf.Pi * since / HopSeconds);
		return new Vector2(0, -up);
	}
}
