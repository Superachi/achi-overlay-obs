using Godot;

// Plays a Motion on a Control: it sets the control's alpha, scale and position from
// how far along it is. Put it in the tree (any parent), and animate Content or a
// child, never a widget itself, whose position and scale are saved.
//
// Presence runs from 0 (gone) to 1 (at rest). Entering raises it, leaving lowers it,
// so playing the other way mid-motion turns around from where it is.
public partial class MotionPlayer : Node
{
	// Tells that a motion ran to its end. Entered is true after entering.
	[Signal]
	public delegate void FinishedEventHandler(bool entered);

	private const float SwellShare = 0.3f;

	private readonly Control _target;
	private Motion _motion;
	private bool _entering;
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

	// Starts entering or leaving, with a sound if the motion has one.
	public void Play(Motion motion, bool entering)
	{
		_motion = motion;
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
		float step = (float)delta / _motion.Duration;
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
		float eased = Ease(progress, _entering);
		float shown = _entering ? eased : 1 - eased;

		float alpha = _motion.Fade ? shown : _presence > 0 ? 1 : 0;
		float scale = (SizeEffect)_motion.Size switch
		{
			SizeEffect.Grow => shown,
			SizeEffect.Bulge => BulgeScale(progress),
			_ => _presence > 0 ? 1 : 0,
		};
		Show(alpha, scale, SlideOffset(shown));
	}

	// Without an effect for a part, it just holds its resting value until the end.
	private void Show(float alpha, float scale, Vector2 offset)
	{
		_target.PivotOffset = _target.Size / 2;
		_target.Modulate = new Color(1, 1, 1, alpha);
		_target.Scale = Vector2.One * scale;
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

	// In: from 0 to past full size, then back to 1. Out: swells, then shrinks to 0.
	private float BulgeScale(float progress)
	{
		float peak = 1 + _motion.BulgeAmount;
		if (_entering)
		{
			float rise = 1 - SwellShare;
			return progress < rise
				? Interpolate(0, peak, progress / rise, Tween.TransitionType.Cubic, Tween.EaseType.Out)
				: Interpolate(peak, 1, (progress - rise) / SwellShare, Tween.TransitionType.Sine,
					Tween.EaseType.InOut);
		}

		return progress < SwellShare
			? Interpolate(1, peak, progress / SwellShare, Tween.TransitionType.Sine,
				Tween.EaseType.InOut)
			: Interpolate(peak, 0, (progress - SwellShare) / (1 - SwellShare),
				Tween.TransitionType.Cubic, Tween.EaseType.In);
	}

	// Fast then slow on the way in, slow then fast on the way out.
	private static float Ease(float progress, bool entering)
	{
		return Interpolate(0, 1, progress, Tween.TransitionType.Cubic,
			entering ? Tween.EaseType.Out : Tween.EaseType.In);
	}

	private static float Interpolate(float from, float to, float t, Tween.TransitionType transition,
		Tween.EaseType ease)
	{
		return Tween.InterpolateValue(from, to - from, Mathf.Clamp(t, 0, 1), 1, transition, ease)
			.AsSingle();
	}
}
