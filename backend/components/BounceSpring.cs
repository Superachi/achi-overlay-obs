using Godot;

// Something that is kicked up and falls back, bouncing as much as set: a hop with physics.
// Kick it, call Update every frame, read Height. Kicks add to the speed it has, so two in
// quick succession make a double bounce. No nodes: it can be tested alone.
public class BounceSpring
{
	// A kick of 1 rises to a height of 1, reaching it this many seconds after the kick.
	private const float RiseTime = 0.18f;
	private const float KickSpeed = 2 / RiseTime;
	private const float Gravity = KickSpeed / RiseTime;
	// How much speed a landing keeps, at a bounciness of 1.
	private const float MostKept = 0.65f;
	// Below this speed on landing it stays down.
	private const float RestSpeed = 0.3f;
	// Longer frames are cut up, so a slow frame doesn't make it tunnel through the ground.
	private const double MaxStep = 1.0 / 120;
	private const float MostHeight = 2;

	private float _speed;

	// How much a landing bounces back: 0 lands flat, 1 bounces a few times.
	public float Bounciness { get; set; } = 0.5f;

	// 0 on the ground; 1 is how high a kick of 1 goes.
	public float Height { get; private set; }

	public bool IsMoving => Height > 0 || _speed != 0;

	public void Kick(float strength)
	{
		_speed += KickSpeed * strength;
	}

	public void Update(double delta)
	{
		while (delta > 0)
		{
			float step = (float)System.Math.Min(delta, MaxStep);
			delta -= step;
			Step(step);
		}
	}

	private void Step(float step)
	{
		if (Height <= 0 && _speed <= 0)
		{
			(Height, _speed) = (0, 0);
			return;
		}

		_speed -= Gravity * step;
		Height += _speed * step;
		if (Height > 0)
		{
			Height = Mathf.Min(Height, MostHeight);
			return;
		}

		// Landed.
		Height = 0;
		float kept = _speed * -Mathf.Clamp(Bounciness, 0, 1) * MostKept;
		_speed = kept < RestSpeed ? 0 : kept;
	}

	public void Reset()
	{
		Height = 0;
		_speed = 0;
	}
}
