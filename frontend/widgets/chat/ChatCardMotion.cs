using System;
using Godot;

// Brings in and takes away the card it is a child of, with the chat's two Motions.
public partial class ChatCardMotion : Node
{
	private readonly ChatStyle _style;
	private MotionPlayer _player;
	// Set while leaving: what to call when the card is gone.
	private Action _gone;

	// Godot needs a constructor without parameters.
	public ChatCardMotion() { }

	public ChatCardMotion(ChatStyle style)
	{
		_style = style;
	}

	// Starts entering at once, so the card never shows at rest first.
	public override void _Ready()
	{
		_player = new MotionPlayer(GetParent<Control>());
		_player.Finished += OnFinished;
		AddChild(_player);
		if (!_style.Enter.HasEffect)
			return;

		_player.Snap(false);
		_player.Play(_style.Enter, true);
	}

	// Calls gone when the card has left, which is at once with nothing to see of it.
	// Mid-entering, it turns around from where it is.
	public void Leave(Action gone)
	{
		if (!_style.Leave.HasEffect)
		{
			gone();
			return;
		}

		_gone = gone;
		_player.Play(_style.Leave, false);
	}

	private void OnFinished(bool entered)
	{
		if (!entered)
			_gone?.Invoke();
	}
}
