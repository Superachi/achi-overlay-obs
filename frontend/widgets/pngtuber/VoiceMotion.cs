using System;
using Godot;

// Moves a control with the voice (issue #102): hop, wiggle, squash and stretch, shake, and
// a sway that runs all the time. Give it the voice's amount (0 to 1) each frame. The control
// must rest at (0, 0), unscaled and unturned. Strengths come from a PngTuberStyle, which can
// change meanwhile; all at 0 leaves the control at rest.
public class VoiceMotion
{
	// At strength 1: pixels, degrees, scale added taller and taken from the width, pixels.
	private const float HopHeight = 40;
	private const float WiggleAngle = 8;
	private const float SquashTaller = 0.25f;
	private const float SquashThinner = 0.15f;
	private const float ShakeDistance = 6;
	private const float SwayAngle = 2;
	private const float SwayDrift = 4;
	// How often a shake jumps in a second, and the swings of a wiggle (slow to fast).
	private const float ShakeJumps = 30;
	private const float WiggleSlow = 2;
	private const float WiggleFast = 6;
	// Seconds for one sway there and back, at speed 1.
	private const float SwayPeriod = 4;
	// The spring the squash follows the voice with: it overshoots a little, which gives the
	// shorter and wider look as a sound settles.
	private const float Stiffness = 500;
	private const float Damping = 20;

	private readonly Control _target;
	private readonly PngTuberStyle _style;
	private readonly BounceSpring _hop = new();
	private readonly SineWave _swayAngle = new(SwayPeriod);
	private readonly SineWave _swayDrift = new(SwayPeriod * 1.7f);
	private double _wigglePhase;
	private double _shakeTime;
	// What the squash is now and how fast it moves, as a spring following the amount.
	private float _stretch;
	private float _stretchSpeed;

	public VoiceMotion(Control target, PngTuberStyle style)
	{
		_target = target;
		_style = style;
	}

	// amount is how much voice there is. kicked: a new sound began, which hops by kick (0 to 1).
	public void Update(double delta, float amount, bool kicked, float kick, Vector2 pivot)
	{
		_hop.Bounciness = _style.Bounciness;
		if (kicked && _style.Hop > 0)
			_hop.Kick(Math.Max(kick, 0.2f));
		_hop.Update(delta);
		if (_style.Hop <= 0)
			_hop.Reset();

		_wigglePhase += delta * Mathf.Tau * Mathf.Lerp(WiggleSlow, WiggleFast, amount);
		_shakeTime += delta;
		FollowStretch(delta, amount);

		float swayStrength = _style.Sway;
		float swayTime = (float)delta * _style.SwaySpeed;
		float swing = (_swayAngle.Update(swayTime) - 0.5f) * 2;
		float drift = (_swayDrift.Update(swayTime) - 0.5f) * 2;

		Vector2 offset = new(0, -_hop.Height * HopHeight * _style.Hop);
		offset += ShakeOffset(amount) * _style.Shake;
		offset += new Vector2(drift * SwayDrift, 0) * swayStrength;

		float turn = (float)Math.Sin(_wigglePhase) * WiggleAngle * _style.Wiggle * amount
			+ swing * SwayAngle * swayStrength;
		float stretch = _stretch * _style.Squash;
		var scale = new Vector2(1 - SquashThinner * stretch, 1 + SquashTaller * stretch);

		_target.PivotOffset = pivot;
		_target.Position = offset;
		_target.Rotation = Mathf.DegToRad(turn);
		_target.Scale = scale;
	}

	// Back at rest at once, as for a widget that was hidden.
	public void Reset()
	{
		_hop.Reset();
		_stretch = 0;
		_stretchSpeed = 0;
		_target.Position = Vector2.Zero;
		_target.Rotation = 0;
		_target.Scale = Vector2.One;
	}

	private void FollowStretch(double delta, float amount)
	{
		// In steps, so a long frame can't make the spring explode.
		double left = delta;
		while (left > 0)
		{
			float step = (float)Math.Min(left, 1.0 / 120);
			left -= step;
			float pull = (amount - _stretch) * Stiffness - _stretchSpeed * Damping;
			_stretchSpeed += pull * step;
			_stretch += _stretchSpeed * step;
		}
	}

	// A new random spot for each jump, closer for a quieter voice.
	private Vector2 ShakeOffset(float amount)
	{
		if (_style.Shake <= 0 || amount <= 0)
			return Vector2.Zero;

		uint seed = (uint)GD.Hash(new Vector2I((int)(_shakeTime * ShakeJumps), 0));
		float angle = (seed & 0xFFFF) / 65535f * Mathf.Tau;
		float distance = (seed >> 16) / 65535f * ShakeDistance * amount;
		return Vector2.FromAngle(angle) * distance;
	}
}
