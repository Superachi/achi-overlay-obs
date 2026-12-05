using System.Collections.Generic;
using Godot;

// A copy of a font drawn as a multichannel signed distance field (MSDF), so letters
// stay smooth while they are turned and scaled, instead of jittering.
public static class SmoothFont
{
	// Must be at least twice the thickest outline, or outlines are cut off.
	private const int PixelRange = TextStyle.MaxOutline * 2;

	private static readonly Dictionary<Font, Font> Copies = new();

	// Without a font it copies the default one.
	public static Font Of(Font font)
	{
		font ??= ThemeDB.FallbackFont;
		if (Copies.TryGetValue(font, out Font copy))
			return copy;

		// FontFile and SystemFont both have these; the original is left as it is.
		copy = (Font)font.Duplicate();
		copy.Set("msdf_pixel_range", PixelRange);
		copy.Set("multichannel_signed_distance_field", true);
		Copies[font] = copy;
		return copy;
	}
}
