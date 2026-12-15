using Godot;

// A bar for a loudness in dBFS, with a thin marker for the peak and the value as text.
// Without a level (Message set) the bar is empty and the message replaces the number.
public partial class LevelMeter : Control
{
	private const float BarHeight = 14;
	private const float Gap = 6;
	private static readonly Color Track = new(1, 1, 1, 0.15f);

	// Both in dBFS, from AudioLevel.Floor to 0.
	public float LevelDb { get; set; } = AudioLevel.Floor;
	public float PeakDb { get; set; } = AudioLevel.Floor;
	// Shown instead of the number, such as "No signal". Empty for the number.
	public string Message { get; set; } = "";
	// A line across the bar at this level, such as a widget's threshold, or null for none.
	public float? ThresholdDb { get; set; }

	public override void _Draw()
	{
		Font font = GetThemeDefaultFont();
		int fontSize = GetThemeDefaultFontSize();
		float textHeight = font.GetHeight(fontSize);
		float barTop = (Size.Y - BarHeight - Gap - textHeight) / 2;
		var bar = new Rect2(0, barTop, Size.X, BarHeight);

		DrawRect(bar, Track);
		if (Message == "")
		{
			float level = Fraction(LevelDb);
			DrawRect(new Rect2(bar.Position, new Vector2(bar.Size.X * level, BarHeight)),
				level > 0.9f ? Palette.Warning : Palette.Accent);

			float peak = bar.Position.X + bar.Size.X * Fraction(PeakDb);
			DrawRect(new Rect2(Mathf.Min(peak, bar.End.X - 2), barTop - 2, 2, BarHeight + 4), Colors.White);

			if (ThresholdDb is float threshold)
			{
				float x = bar.Position.X + bar.Size.X * Fraction(threshold);
				DrawRect(new Rect2(Mathf.Min(x, bar.End.X - 2), barTop - 5, 2, BarHeight + 10), Palette.Warning);
			}
		}

		string text = Message != "" ? Message : $"{LevelDb:0} dB";
		DrawString(font, new Vector2(0, bar.End.Y + Gap + font.GetAscent(fontSize)), text,
			HorizontalAlignment.Center, Size.X, fontSize, Colors.White);
	}

	// Only redraws when something changed.
	public void Show(float levelDb, float peakDb, string message, float? thresholdDb = null)
	{
		if (levelDb == LevelDb && peakDb == PeakDb && message == Message && thresholdDb == ThresholdDb)
			return;

		ThresholdDb = thresholdDb;
		LevelDb = levelDb;
		PeakDb = peakDb;
		Message = message;
		QueueRedraw();
	}

	public override void _Notification(int what)
	{
		if (what == NotificationResized)
			QueueRedraw();
	}

	private static float Fraction(float db)
	{
		return Mathf.Clamp((db - AudioLevel.Floor) / -AudioLevel.Floor, 0, 1);
	}
}
