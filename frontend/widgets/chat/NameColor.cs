using Godot;

// The colour a name is drawn in: the user's own, or one of Twitch's defaults,
// lightened or darkened when it would be hard to read.
public static class NameColor
{
	// The contrast the web's accessibility guidelines ask for small text.
	private const float MinContrast = 4.5f;
	private const float MixStep = 0.05f;

	// For users who never picked a colour.
	private static readonly string[] Defaults = [
		"#FF0000", "#0000FF", "#008000", "#B22222", "#FF7F50",
		"#9ACD32", "#FF4500", "#2E8B57", "#DAA520", "#D2691E",
		"#5F9EA0", "#1E90FF", "#FF69B4", "#8A2BE2", "#00FF7F",
	];

	// The colour as it is. "picked" is "#RRGGBB", or empty.
	public static Color Own(string username, string picked) =>
		Color.FromHtml(Color.HtmlIsValid(picked) ? picked : DefaultFor(username));

	// Made readable on "box", which is what the name is drawn on.
	public static Color For(string username, string picked, Color box)
	{
		Color color = Own(username, picked);

		// Mixes in white or black, whichever can stand out more from the box, until
		// it does so enough.
		Color target = Contrast(Colors.White, box) >= Contrast(Colors.Black, box)
			? Colors.White
			: Colors.Black;
		while (Contrast(color, box) < MinContrast)
			color = color.Lerp(target, MixStep);

		return color;
	}

	// The same name always gets the same colour. GetHashCode would differ every run.
	private static string DefaultFor(string username)
	{
		uint hash = 0;
		foreach (char letter in username.ToLowerInvariant())
			hash = unchecked(hash * 31 + letter);

		return Defaults[hash % Defaults.Length];
	}

	// From 1 (the same) to 21 (black on white).
	private static float Contrast(Color first, Color second)
	{
		float a = Brightness(first);
		float b = Brightness(second);
		return (Mathf.Max(a, b) + 0.05f) / (Mathf.Min(a, b) + 0.05f);
	}

	// How bright a colour looks: green counts far more than blue.
	private static float Brightness(Color color)
	{
		Color linear = color.SrgbToLinear();
		return 0.2126f * linear.R + 0.7152f * linear.G + 0.0722f * linear.B;
	}
}
