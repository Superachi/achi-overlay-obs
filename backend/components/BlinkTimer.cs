using System;

// Says when to blink: open for a random wait, closed for a moment, and so on. While held
// off (during another motion) it waits, and doesn't start a blink. Seconds in, a yes or no
// out; no nodes, so it can be tested alone.
public class BlinkTimer
{
	private readonly Random _random;
	private double _left = -1;
	private double _closedLeft;

	public BlinkTimer(int? seed = null)
	{
		_random = seed is null ? new Random() : new Random(seed.Value);
	}

	// Whether the eyes are closed now.
	public bool Closed => _closedLeft > 0;

	// The wait before each blink is somewhere between min and max seconds; a blink lasts
	// duration seconds. Returns Closed.
	public bool Update(double delta, double min, double max, double duration, bool holdOff)
	{
		if (_closedLeft > 0)
		{
			_closedLeft -= delta;
			return Closed;
		}

		if (_left < 0)
			_left = NextWait(min, max);

		if (holdOff)
			return false;

		_left -= delta;
		if (_left <= 0)
		{
			_closedLeft = Math.Max(duration, 0.001);
			_left = NextWait(min, max);
		}

		return Closed;
	}

	// Open again, with a fresh wait, as when blinking was off.
	public void Reset()
	{
		_closedLeft = 0;
		_left = -1;
	}

	private double NextWait(double min, double max)
	{
		double low = Math.Min(min, max);
		return low + _random.NextDouble() * (Math.Max(min, max) - low);
	}
}
