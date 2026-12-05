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
		_text = new CenteredText(style, animation);
		AddChild(_text);
		_text.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);

		// The text moves, not us, so that we can cut it off at our edges.
		_player = new MotionPlayer(_text);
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
