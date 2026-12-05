using Godot;

// A centred text that can come and go with a Motion. With a motion that has no effect,
// it is there or gone at once.
public partial class MovingText : Control
{
	private readonly CenteredText _text;
	private readonly MotionPlayer _player;

	// Godot needs a constructor without parameters.
	public MovingText() : this(new TextStyle()) { }

	public MovingText(TextStyle style, TextAnimation animation = null)
	{
		MouseFilter = MouseFilterEnum.Ignore;
		// The holder moves, not us, so that we can cut the text off at our edges. Nor the
		// text itself: placing it would keep the size a tall text once gave it.
		var holder = new Control { MouseFilter = MouseFilterEnum.Ignore };
		AddChild(holder);
		holder.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);

		_text = new CenteredText(style, animation);
		holder.AddChild(_text);
		_text.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);

		_player = new MotionPlayer(holder);
		AddChild(_player);
	}

	public StyledLabel Label => _text.Label;

	public bool IsMoving => _player.IsPlaying;

	public string Value
	{
		get => _text.Value;
		set => _text.Value = value;
	}

	// The motion's own duration, shortened to fit. At a constant speed it fills the
	// time instead, so it arrives just as the next change starts.
	private static float Seconds(Motion motion, float? stays)
	{
		if (stays is not float time)
			return motion.Duration;

		return motion.ConstantSpeed ? time : Mathf.Min(motion.Duration, time);
	}

	// Comes in. "stays" is the seconds until the next change, if one is coming.
	public void Enter(Motion motion, float? stays = null)
	{
		_player.Snap(!motion.HasEffect);
		if (motion.HasEffect)
			_player.Play(motion, true, Seconds(motion, stays));
	}

	public void Leave(Motion motion, float? stays = null)
	{
		_player.Snap(motion.HasEffect);
		if (motion.HasEffect)
			_player.Play(motion, false, Seconds(motion, stays));
	}

	// Gone at once.
	public void Clear()
	{
		_player.Snap(false);
	}
}
