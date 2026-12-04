using Godot;

// The default font, made bold, slanted into italics, both or neither.
public static class ChatFont
{
	private const float Embolden = 0.8f;
	private const float Slant = 0.2f;

	public static Font Create(bool bold, bool italic)
	{
		// Without a base font it varies the default one.
		var font = new FontVariation { VariationEmbolden = bold ? Embolden : 0 };
		if (italic)
			font.VariationTransform = new Transform2D(new Vector2(1, Slant), Vector2.Down, Vector2.Zero);

		return font;
	}
}
