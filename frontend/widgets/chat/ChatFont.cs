using Godot;

// A font made bold, slanted into italics, both or neither.
public static class ChatFont
{
	private const float Embolden = 0.8f;
	private const float Slant = 0.2f;

	// Without a base font it varies the default one.
	public static Font Create(bool bold, bool italic, Font baseFont = null)
	{
		var font = new FontVariation { BaseFont = baseFont, VariationEmbolden = bold ? Embolden : 0 };
		if (italic)
			font.VariationTransform = new Transform2D(new Vector2(1, Slant), Vector2.Down, Vector2.Zero);

		return font;
	}
}
