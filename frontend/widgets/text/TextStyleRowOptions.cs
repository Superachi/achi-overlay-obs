// What TextStyleRows can do differently, for a widget whose text has limits.
// MaxSize is the largest size on offer. Without SizePreview the size has no slider,
// for text where a passing large size does harm. Lines are underline and
// strikethrough. Defaults is what reset gives, for a style that starts out differently.
// Without Colour the text colour is left out, for text coloured by another setting.
public record TextStyleRowOptions(int MaxSize = TextStyle.MaxSize, bool SizePreview = true,
	bool Lines = true, TextStyle Defaults = null, string ColourTooltip = null,
	bool Colour = true);
