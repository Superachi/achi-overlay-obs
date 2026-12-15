using Godot;

// A scrolling graph of the last few seconds of loudness in dBFS: newest on the right.
// Points are added at a fixed rate, not every frame. Smooth draws a curve through them
// instead of straight lines.
public partial class LevelGraph : Control
{
	// How many seconds the graph shows.
	private const double Seconds = 10;
	private const int SegmentsPerPoint = 4;
	private static readonly Color Track = new(1, 1, 1, 0.15f);
	private static readonly Color Grid = new(1, 1, 1, 0.1f);
	private static readonly Color Label = new(1, 1, 1, 0.6f);

	// Oldest first, as a ring: _next is where the next one goes.
	private float[] _values = [];
	// Reused by every redraw.
	private Vector2[] _points = [];
	private Vector2[] _curve = [];
	private static readonly string[] DbLabels = ["-60 dB", "-40 dB", "-20 dB", "0 dB"];
	private static readonly string StartLabel = StartLabel;
	private int _next;

	// Seconds between points; set with Configure.
	public double Interval { get; private set; }
	public bool Smooth { get; set; }

	public LevelGraph()
	{
		Configure(0.1);
	}

	// Sets the time between points, and clears the graph.
	public void Configure(double interval)
	{
		Interval = interval;
		_values = new float[(int)System.Math.Round(Seconds / interval)];
		System.Array.Fill(_values, AudioLevel.Floor);
		_points = new Vector2[_values.Length];
		_curve = new Vector2[(_values.Length - 1) * SegmentsPerPoint + 1];
		_next = 0;
		QueueRedraw();
	}

	public void Add(float db)
	{
		_values[_next] = db;
		_next = (_next + 1) % _values.Length;
		QueueRedraw();
	}

	public override void _Draw()
	{
		DrawRect(new Rect2(Vector2.Zero, Size), Track);
		Font font = GetThemeDefaultFont();
		int fontSize = GetThemeDefaultFontSize() - 4;
		float ascent = font.GetAscent(fontSize);

		// A line every 10 dB, named every 20. The text sits on the line.
		for (int db = -50; db <= 0; db += 10)
		{
			float y = YFor(db);
			if (db < 0)
				DrawLine(new Vector2(0, y), new Vector2(Size.X, y), Grid);

			if (db % 20 == 0)
				DrawString(font, new Vector2(4, Mathf.Max(y - 2, ascent)), DbLabels[(db + 60) / 20],
					HorizontalAlignment.Left, -1, fontSize, Label);
		}

		DrawString(font, new Vector2(4, Size.Y - 3), $"-{Seconds:0} s", HorizontalAlignment.Left,
			-1, fontSize, Label);
		DrawString(font, new Vector2(0, Size.Y - 3), "now", HorizontalAlignment.Right, Size.X - 4,
			fontSize, Label);

		int count = _values.Length;
		Vector2[] points = _points;
		for (int index = 0; index < count; index++)
			points[index] = new Vector2(Size.X * index / (count - 1), YFor(_values[(_next + index) % count]));

		DrawPolyline(Smooth ? Curve(points) : points, Palette.Accent, 2, true);
	}

	// Catmull-Rom through the points, kept inside the graph.
	private Vector2[] Curve(Vector2[] points)
	{
		Vector2[] line = _curve;
		for (int index = 0; index < points.Length - 1; index++)
		{
			Vector2 before = points[System.Math.Max(index - 1, 0)];
			Vector2 after = points[System.Math.Min(index + 2, points.Length - 1)];
			for (int step = 0; step < SegmentsPerPoint; step++)
			{
				Vector2 point = points[index].CubicInterpolate(points[index + 1], before, after,
					(float)step / SegmentsPerPoint);
				line[index * SegmentsPerPoint + step] = new Vector2(point.X, Mathf.Clamp(point.Y, 0, Size.Y));
			}
		}

		line[^1] = points[^1];
		return line;
	}

	public override void _Notification(int what)
	{
		if (what == NotificationResized)
			QueueRedraw();
	}

	private float YFor(float db)
	{
		return Size.Y * (1 - Mathf.Clamp((db - AudioLevel.Floor) / -AudioLevel.Floor, 0, 1));
	}
}
