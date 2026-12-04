using Godot;

// A number that glides towards its target, slowing down as it gets there.
// Set Target at any time, call Update every frame and read Current.
public class SmoothValue
{
	private const float SnapDistance = 0.001f;
	private readonly float _speed;

	// A higher speed arrives sooner.
	public SmoothValue(float speed, float start = 0)
	{
		_speed = speed;
		Current = start;
		Target = start;
	}

	public float Current { get; private set; }
	public float Target { get; set; }

	// There at once, without gliding.
	public void Jump(float value)
	{
		Current = value;
		Target = value;
	}

	public float Update(double delta)
	{
		// Covers the same share of the distance per second at any frame rate.
		float weight = 1 - Mathf.Exp(-_speed * (float)delta);
		Current = Mathf.Lerp(Current, Target, weight);

		if (Mathf.Abs(Target - Current) < SnapDistance)
			Current = Target;

		return Current;
	}
}
