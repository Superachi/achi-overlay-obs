using System;

// Waits until a new value has stayed the same for a moment, so that work as heavy as
// cutting a sprite sheet isn't done at every step of a slider being dragged.
public class Settling<T>(double wait) where T : IEquatable<T>
{
	private T _seen;
	private double _time;

	// Call every frame while the value differs from the one in use. True once it has stayed
	// the same for long enough.
	public bool Done(T value, double delta)
	{
		// Changing again starts the wait over.
		_time = value.Equals(_seen) ? _time + delta : 0;
		_seen = value;
		return _time >= wait;
	}

	// For when the value in use is wanted again.
	public void Reset() => _time = 0;
}
