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

	// Comes in, taking no longer than the longest given.
	public void Enter(Motion motion, float longest = Motion.MaxDuration)
	{
		_player.Snap(!motion.HasEffect);
		if (motion.HasEffect)
			_player.Play(motion, true, Mathf.Min(motion.Duration, longest));
	}

	public void Leave(Motion motion, float longest = Motion.MaxDuration)
	{
		_player.Snap(motion.HasEffect);
		if (motion.HasEffect)
			_player.Play(motion, false, Mathf.Min(motion.Duration, longest));
	}

	// Gone at once.
	public void Clear()
	{
		_player.Snap(false);
	}
}
