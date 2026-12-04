using Godot;

// The colour a name is drawn in: the user's own, or one of Twitch's defaults,
// lightened when it would be hard to read.
public static class NameColor
{
	// The box in theme.tres, without its see-through.
	private static readonly Color Box = new(0.12f, 0.12f, 0.13f);
	// The contrast the web's accessibility guidelines ask for small text.
	private const float MinContrast = 4.5f;
	private const float LightenStep = 0.05f;

	// For users who never picked a colour.
	private static readonly string[] Defaults = [
		"#FF0000", "#0000FF", "#008000", "#B22222", "#FF7F50",
		"#9ACD32", "#FF4500", "#2E8B57", "#DAA520", "#D2691E",
		"#5F9EA0", "#1E90FF", "#FF69B4", "#8A2BE2", "#00FF7F",
	];

	// "picked" is "#RRGGBB", or empty.
	public static Color For(string username, string picked)
	{
		Color color = Color.FromHtml(Color.HtmlIsValid(picked) ? picked : DefaultFor(username));

		// Mixes in white until it stands out enough from the box.
		while (Contrast(color, Box) < MinContrast)
			color = color.Lerp(Colors.White, LightenStep);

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
	private static float Contrast(Color light, Color dark)
	{
		return (Brightness(light) + 0.05f) / (Brightness(dark) + 0.05f);
	}

	// How bright a colour looks: green counts far more than blue.
	private static float Brightness(Color color)
	{
		Color linear = color.SrgbToLinear();
		return 0.2126f * linear.R + 0.7152f * linear.G + 0.0722f * linear.B;
	}
}
