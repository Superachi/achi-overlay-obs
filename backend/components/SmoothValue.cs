using Godot;

// A number that glides towards its target, slowing down as it gets there.
// Set Target at any time, call Update every frame and read Current.
public class SmoothValue
{
	private const float SnapDistance = 0.001f;
	public SmoothValue(float speed, float start = 0)
	{
		Speed = speed;
		Current = start;
		Target = start;
	}

	// A higher speed arrives sooner.
	public float Speed { get; set; }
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
		float weight = 1 - Mathf.Exp(-Speed * (float)delta);
		Current = Mathf.Lerp(Current, Target, weight);

		if (Mathf.Abs(Target - Current) < SnapDistance)
			Current = Target;

		return Current;
	}
}
