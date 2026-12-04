using Godot;

// One card entering or leaving, with the settings as they were when this was made.
// At rest a card is whole, solid and in its place; gone is the other end.
public class ChatMotionRun
{
	// Null for a part that is off.
	private readonly SmoothValue _scale;
	private readonly SmoothValue _alpha;
	private readonly SmoothValue _distance;
	private readonly Vector2 _side;

	public ChatMotionRun(ChatMotion motion, bool entering)
	{
		// Entering goes from gone to rest, leaving the other way.
		float from = entering ? 0 : 1;
		_scale = Part(motion.Grow, from, 1 - from);
		_alpha = Part(motion.Fade, from, 1 - from);

		_side = (SlideSide)motion.SlideFrom switch
		{
			SlideSide.Left => Vector2.Left,
			SlideSide.Right => Vector2.Right,
			SlideSide.Top => Vector2.Up,
			SlideSide.Bottom => Vector2.Down,
			_ => Vector2.Zero,
		};
		if (_side != Vector2.Zero)
		{
			float far = motion.SlideDistance;
			_distance = Part(motion.SlideSpeed, entering ? far : 0, entering ? 0 : far);
		}
	}

	public float Scale => _scale?.Current ?? 1;
	public float Alpha => _alpha?.Current ?? 1;
	// From the card's place.
	public Vector2 Offset => _side * (_distance?.Current ?? 0);

	// Whether every part has arrived, which is at once if all are off.
	public bool IsDone => IsDoneWith(_scale) && IsDoneWith(_alpha) && IsDoneWith(_distance);

	public void Update(double delta)
	{
		_scale?.Update(delta);
		_alpha?.Update(delta);
		_distance?.Update(delta);
	}

	private static SmoothValue Part(float speed, float start, float end)
	{
		return speed > 0 ? new SmoothValue(speed, start) { Target = end } : null;
	}

	private static bool IsDoneWith(SmoothValue part)
	{
		return part is null || part.Current == part.Target;
	}
}
