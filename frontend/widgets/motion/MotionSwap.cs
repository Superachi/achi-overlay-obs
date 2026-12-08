using System;
using Godot;

// Changes what is shown with motions: the old value leaves, then the new one comes in.
// A plain Control that is moved as a whole, so put the content in it, full rect. It
// doesn't show anything itself: show is called when the content has to change. Without
// an effect on a side, that side is instant. The value "" is nothing to be seen.
public partial class MotionSwap : Control
{
	private readonly MotionPlayer _player;
	private readonly Motion _enter;
	private readonly Motion _exit;
	private readonly Action<string> _show;
	private string _shown;
	private string _next;
	private bool _leaving;

	// Godot needs a constructor without parameters.
	public MotionSwap() : this(new Motion("enter"), new Motion("exit"), "", _ => { }) { }

	// shown is what the content shows to start with.
	public MotionSwap(Motion enter, Motion exit, string shown, Action<string> show)
	{
		_enter = enter;
		_exit = exit;
		_shown = _next = shown;
		_show = show;
		MouseFilter = MouseFilterEnum.Ignore;

		_player = new MotionPlayer(this);
		_player.Finished += entered =>
		{
			if (!entered)
				Arrive();
		};
		AddChild(_player);
	}

	// Call it as often as you like: only another value starts a swap. While the old one
	// is leaving, the latest value is what comes in. Not animated shows it at once.
	public void Set(string value, bool animated)
	{
		_next = value;
		if (!animated)
		{
			if (_shown != value || _player.IsPlaying)
				Snap();
		}
		else if (!_leaving && _shown != value)
		{
			Leave();
		}
	}

	// Plays a swap to the same value, to see what the motions look like.
	public void Replay()
	{
		if (!_leaving && _shown != "")
			Leave();
	}

	private void Leave()
	{
		if (_shown == "" || !_exit.HasEffect)
		{
			Arrive();
			return;
		}

		_leaving = true;
		// From where it is, which may be halfway in.
		_player.LeaveFromHere(_exit);
	}

	private void Arrive()
	{
		bool moves = _next != "" && _enter.HasEffect;
		_leaving = false;
		Change();
		_player.Snap(!moves);
		if (moves)
			_player.Play(_enter, true);
	}

	private void Snap()
	{
		_leaving = false;
		Change();
		_player.Snap(true);
	}

	private void Change()
	{
		if (_shown == _next)
			return;

		_shown = _next;
		_show(_shown);
	}
}
