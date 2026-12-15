using System;

// How the list moves: a step slides it to the next whole position, and a step during a
// slide carries on from the speed it has, so fast clicks stay smooth.
public partial class RotatorWidget
{
	// The slide in progress: from where, to which whole position, how long it takes, how
	// far along it is (0-1) and the speed it started with, in words a second.
	private double _from;
	private double _to;
	private double _duration = 1;
	private double _progress = 1;
	private double _startSpeed;

	private bool Sliding => _progress < 1;

	// One word on, or back with -1. Starts the pause over.
	public void Step(int by)
	{
		if (!IsDrawn || _list.Count <= WordsShown)
			return;

		_startSpeed = Sliding ? Speed() : 0;
		_from = ListPosition();
		_to += by;
		// Farther than one word takes proportionally longer, so the speed stays the same.
		_duration = SlideTime * Math.Max(1, Math.Abs(_to - _from));
		_progress = 0;
		_wait = Pause;
		Sounds.Play(Tick);

		_log.Debug("Rotator {Widget} stepped by {By}", Name, by);
	}

	private void AdvanceSlide(double delta)
	{
		_progress = Math.Min(1, _progress + delta / _duration);
	}

	// A list that fits stands still at the top.
	private void ResetSlide()
	{
		_from = _to = 0;
		_progress = 1;
	}

	// Where the list is now: a cubic between the two positions that starts at the speed it
	// had (nothing, when still) and ends standing.
	private double ListPosition()
	{
		double s = _progress;
		double start = 2 * s * s * s - 3 * s * s + 1;
		double speed = s * s * s - 2 * s * s + s;
		double end = -2 * s * s * s + 3 * s * s;
		return start * _from + speed * _duration * _startSpeed + end * _to;
	}

	// Words a second, now.
	private double Speed()
	{
		double s = _progress;
		double start = 6 * s * s - 6 * s;
		double speed = 3 * s * s - 4 * s + 1;
		double end = -6 * s * s + 6 * s;
		return (start * _from + speed * _duration * _startSpeed + end * _to) / _duration;
	}
}
