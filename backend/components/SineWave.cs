using System;
using Godot;

// A number that swings smoothly back and forth between 0 and 1, along a sine wave.
// Call Update every frame and read Current. The companion of SmoothValue.
public class SineWave
{
	// Seconds for one full swing there and back.
	private readonly float _period;
	private double _time;

	public SineWave(float period)
	{
		_period = period;
	}

	// Starts at 0, is 1 half a period later.
	public float Current => 0.5f - 0.5f * (float)Math.Cos(_time / _period * Mathf.Tau);

	public float Update(double delta)
	{
		// Wrapped, so it stays precise however long we run.
		_time = (_time + delta) % _period;
		return Current;
	}

	public void Restart()
	{
		_time = 0;
	}
}
