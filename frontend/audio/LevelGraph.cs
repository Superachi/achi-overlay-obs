using Godot;

// A scrolling graph of the last few seconds of loudness in dBFS: newest on the right.
// Points are added a few times a second, not every frame.
public partial class LevelGraph : Control
{
	// How many points are kept, and the seconds between them (about 10 s in all).
	private const int Points = 150;
	public const double Interval = 1.0 / 15;
	private static readonly Color Track = new(1, 1, 1, 0.15f);
	private static readonly Color Grid = new(1, 1, 1, 0.1f);

	// Oldest first, as a ring: _next is where the next one goes.
	private readonly float[] _values = new float[Points];
	private int _next;

	public LevelGraph()
	{
		System.Array.Fill(_values, AudioLevel.Floor);
	}

	public void Add(float db)
	{
		_values[_next] = db;
		_next = (_next + 1) % Points;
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

		var line = new Vector2[Points];
		for (int index = 0; index < Points; index++)
		{
			float x = Size.X * index / (Points - 1);
			line[index] = new Vector2(x, YFor(_values[(_next + index) % Points]));
		}

		DrawPolyline(line, Palette.Accent, 2, true);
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
