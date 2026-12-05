using Godot;

// Plays a Motion on a Control: it sets the control's alpha, scale and position from
// how far along it is. Put it in the tree (any parent), and animate Content or a
// child, never a widget itself, whose position and scale are saved.
//
// Presence runs from 0 (gone) to 1 (at rest). Entering raises it, leaving lowers it,
// so playing the other way mid-motion turns around from where it is.
public partial class MotionPlayer : Node
{
	// A control with a scale of exactly 0 has no way back from the screen to itself.
	private const float SmallestScale = 0.001f;

	// Tells that a motion ran to its end. Entered is true after entering.
	[Signal]
	public delegate void FinishedEventHandler(bool entered);

	private readonly Control _target;
	private Motion _motion;
	private bool _entering;
	private float _duration;
	private float _presence = 1;

	public MotionPlayer(Control target)
	{
		_target = target;
	}

	// Godot turns processing on when a node with _Process gets ready, so turning it
	// off any earlier doesn't hold. Only a motion that was already started runs.
	public override void _Ready()
	{
		SetProcess(_motion is not null);
	}

	// Where the target is at rest, which slides are measured from.
	public Vector2 Rest { get; set; }

	// Whether a motion is under way.
	public bool IsPlaying => IsProcessing();

	// Starts entering or leaving, with a sound if the motion has one. A duration in
	// seconds can be given instead of the motion's own.
	public void Play(Motion motion, bool entering, float? duration = null)
	{
		_motion = motion;
		_duration = duration ?? motion.Duration;
		_entering = entering;
		Sounds.Play(motion.Sound);
		SetProcess(true);
		Apply();
	}

	// Jumps to shown or gone, with no motion.
	public void Snap(bool shown)
	{
		_presence = shown ? 1 : 0;
		SetProcess(false);
		_motion = null;
		Apply();
	}

	public override void _Process(double delta)
	{
		float step = (float)delta / _duration;
		_presence = Mathf.Clamp(_presence + (_entering ? step : -step), 0, 1);
		Apply();

		bool done = _entering ? _presence >= 1 : _presence <= 0;
		if (!done)
			return;

		SetProcess(false);
		EmitSignal(SignalName.Finished, _entering);
	}

	private void Apply()
	{
		// At rest, and with no motion, everything is as it was.
		if (_motion is null)
		{
			Show(_presence, 1, Vector2.Zero);
			return;
		}

		// Progress of the motion itself: 0 at its start, 1 at its end.
		float progress = _entering ? _presence : 1 - _presence;
		float eased = Curves.EaseInOrOut(progress, _entering);
		float shown = _entering ? eased : 1 - eased;

		float alpha = _motion.Fade ? shown : _presence > 0 ? 1 : 0;
		float scale = (SizeEffect)_motion.Size switch
		{
			SizeEffect.Grow => shown,
			SizeEffect.Bulge => Curves.Bulge(progress, _motion.BulgeAmount, _entering),
			_ => _presence > 0 ? 1 : 0,
		};
		Show(alpha, scale, SlideOffset(shown));
	}

	// Without an effect for a part, it just holds its resting value until the end.
	private void Show(float alpha, float scale, Vector2 offset)
	{
		_target.PivotOffset = _target.Size / 2;
		_target.Modulate = new Color(1, 1, 1, alpha);
		_target.Scale = Vector2.One * Mathf.Max(scale, SmallestScale);
		_target.Position = Rest + offset;
	}

	private Vector2 SlideOffset(float shown)
	{
		Vector2 side = (SlideSide)_motion.SlideFrom switch
		{
			SlideSide.Left => Vector2.Left,
			SlideSide.Right => Vector2.Right,
			SlideSide.Top => Vector2.Up,
			SlideSide.Bottom => Vector2.Down,
			_ => Vector2.Zero,
		};
		return side * _motion.SlideDistance * (1 - shown);
	}
}
