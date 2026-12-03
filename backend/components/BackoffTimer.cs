using Godot;
using System;

// A one-shot Timer whose wait doubles each time it's scheduled.
// Add it to the scene tree and subscribe to the built-in Timeout signal.
public partial class BackoffTimer : Timer
{
	private double _nextDelay;

	// Seconds.
	public double FirstDelay { get; init; } = 1;
	public double MaxDelay { get; init; } = 30;

	public override void _Ready()
	{
		OneShot = true;
	}

	// Starts waiting and returns how long the wait is.
	public double Schedule()
	{
		double delay = Math.Max(_nextDelay, FirstDelay);
		_nextDelay = Math.Min(delay * 2, MaxDelay);

		Start(delay);
		return delay;
	}

	// Call after a success, so the next wait is short again.
	public void Reset()
	{
		_nextDelay = FirstDelay;
	}

	// Stops a pending wait, so Timeout won't fire.
	public void Cancel()
	{
		Stop();
		Reset();
	}
}
