using System;
using Godot;

// Plays an AccentStyle once on a Control: it moves, turns or swells, then is back exactly
// where it was. Put it in the tree (any parent) and animate a plain control around the
// content, never a widget itself, whose position and scale are saved. The control must
// rest at (0, 0), unscaled and unturned.
public partial class AccentPlayer : Node
{
	// At strength 1: pixels, scale added, degrees, pixels.
	private const float HopHeight = 20;
	private const float BulgeAmount = 0.1f;
	private const float WiggleAngle = 3;
	// Squash: how much flatter and wider it gets at most.
	private const float SquashFlatten = 0.2f;
	private const float SquashWiden = 0.12f;
	private const float WobbleRadius = 6;
	private const float ShakeDistance = 6;
	// How many times a second a shake jumps, and how many swings a wiggle makes.
	private const float ShakeJumps = 30;
	private const float WiggleSwings = 2;

	private readonly Control _target;
	private readonly AccentStyle _style;
	// What the running one started with, as a change of settings only counts next time.
	private AccentEffect _effect;
	private float _strength;
	private float _duration;
	private double _elapsed;
	private Vector2 _pivot;

	// Godot needs a constructor without parameters.
	public AccentPlayer() { }

	public AccentPlayer(Control target, AccentStyle style)
	{
		_target = target;
		_style = style;
	}

	public override void _Ready()
	{
		SetProcess(false);
	}

	public bool IsPlaying => IsProcessing();

	// Starts over, turning and scaling around pivot, in the target's own coordinates.
	// Nothing happens with the effect set to None.
	public void Play(Vector2 pivot)
	{
		Stop();
		_effect = (AccentEffect)_style.Effect;
		if (_effect == AccentEffect.None)
			return;

		_strength = _style.Strength;
		_duration = _style.Duration;
		_pivot = pivot;
		_elapsed = 0;
		SetProcess(true);
	}

	// Back at rest at once.
	public void Stop()
	{
		SetProcess(false);
		Show(Vector2.Zero, Vector2.One, 0);
	}

	public override void _Process(double delta)
	{
		// Switched to another effect meanwhile: no more of this one.
		if ((AccentEffect)_style.Effect != _effect)
		{
			Stop();
			return;
		}

		_elapsed += delta;
		float t = (float)Mathf.Min(_elapsed / _duration, 1);
		float fading = 1 - t;
		switch (_effect)
		{
			case AccentEffect.Hop:
				Show(new Vector2(0, -HopHeight * _strength * Mathf.Sin(Mathf.Pi * t)), Vector2.One, 0);
				break;
			case AccentEffect.Bulge:
				Show(Vector2.Zero, Vector2.One * (1 + BulgeAmount * _strength * Mathf.Sin(Mathf.Pi * t)), 0);
				break;
			case AccentEffect.Wobble:
				// A loop that starts and ends at rest.
				var loop = new Vector2(Mathf.Sin(Mathf.Tau * t), 1 - Mathf.Cos(Mathf.Tau * t));
				Show(loop * WobbleRadius * _strength * fading, Vector2.One, 0);
				break;
			case AccentEffect.Wiggle:
				float swing = Mathf.Sin(Mathf.Tau * WiggleSwings * t) * fading;
				Show(Vector2.Zero, Vector2.One, Mathf.DegToRad(WiggleAngle * _strength) * swing);
				break;
			case AccentEffect.Shake:
				Show(ShakeOffset(), Vector2.One, 0);
				break;
			case AccentEffect.Squash:
				// Flat and wide first, then a little tall and thin, then at rest.
				float flat = Mathf.Sin(Mathf.Tau * t) * fading * _strength;
				Show(Vector2.Zero, new Vector2(1 + SquashWiden * flat, 1 - SquashFlatten * flat), 0);
				break;
		}

		if (t >= 1)
			Stop();
	}

	// A new random spot for each jump, closer as it dies down.
	private Vector2 ShakeOffset()
	{
		long jump = (long)(_elapsed * ShakeJumps);
		uint seed = (uint)GD.Hash(new Vector2I((int)jump, 0));
		float angle = (seed & 0xFFFF) / 65535f * Mathf.Tau;
		float distance = (seed >> 16) / 65535f * ShakeDistance * _strength;
		float fading = 1 - (float)Math.Min(_elapsed / _duration, 1);
		return Vector2.FromAngle(angle) * distance * fading;
	}

	private void Show(Vector2 offset, Vector2 scale, float rotation)
	{
		_target.PivotOffset = _pivot;
		_target.Position = offset;
		_target.Scale = scale;
		_target.Rotation = rotation;
	}
}
