using Godot;

// One part of an alert: the image or the text. The container places this node, and
// motions move Mover inside it, so each part can move on its own.
public partial class AlertPart : Control
{
	private readonly MotionPlayer _player;

	public Control Mover { get; } = new() { MouseFilter = MouseFilterEnum.Ignore };

	public bool IsMoving => _player.IsPlaying;

	public AlertPart()
	{
		MouseFilter = MouseFilterEnum.Ignore;
		SizeFlagsHorizontal = SizeFlags.ShrinkCenter;
		SizeFlagsVertical = SizeFlags.ShrinkCenter;
		AddChild(Mover);
		_player = new MotionPlayer(Mover);
		AddChild(_player);
	}

	// Takes the size of what is in it.
	public void Fit(Vector2 size)
	{
		CustomMinimumSize = size;
		Mover.Size = size;
	}

	// Without an effect, or with nothing in it, the part is just there.
	public void Enter(Motion motion)
	{
		bool moves = Visible && motion.HasEffect;
		_player.Snap(!moves);
		if (moves)
			_player.Play(motion, entering: true);
	}

	// Without an effect it is gone at once.
	public void Leave(Motion motion)
	{
		if (Visible && motion.HasEffect)
			_player.Play(motion, entering: false);
		else
			_player.Snap(false);
	}

	// Ends any motion.
	public void Stop()
	{
		_player.Snap(true);
	}
}
