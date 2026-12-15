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

	// Oldest first, as a ring: _next is where the next one goes.
	private float[] _values = [];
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
		// Every 20 dB.
		for (float db = -40; db < 0; db += 20)
		{
			float y = YFor(db);
			DrawLine(new Vector2(0, y), new Vector2(Size.X, y), Grid);
		}

		int count = _values.Length;
		var points = new Vector2[count];
		for (int index = 0; index < count; index++)
			points[index] = new Vector2(Size.X * index / (count - 1), YFor(_values[(_next + index) % count]));

		DrawPolyline(Smooth ? Curve(points) : points, Palette.Accent, 2, true);
	}

	// Catmull-Rom through the points, kept inside the graph.
	private Vector2[] Curve(Vector2[] points)
	{
		var line = new Vector2[(points.Length - 1) * SegmentsPerPoint + 1];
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
