using Godot;

// The shapes of animations, as plain math: give them how far along you are (0 to 1)
// and apply the result to anything. For moving a whole control, see MotionPlayer.
public static class Curves
{
	// The last part of a bulge in, and the first part of a bulge out.
	private const float SwellShare = 0.3f;

	// Godot's easing equations, between two values. t is held within 0 and 1.
	public static float Interpolate(float from, float to, float t,
		Tween.TransitionType transition, Tween.EaseType ease)
	{
		return Tween.InterpolateValue(from, to - from, Mathf.Clamp(t, 0, 1), 1, transition, ease)
			.AsSingle();
	}

	// From 0 to 1: fast then slow on the way in, slow then fast on the way out.
	public static float EaseInOrOut(float progress, bool entering)
	{
		return Interpolate(0, 1, progress, Tween.TransitionType.Cubic,
			entering ? Tween.EaseType.Out : Tween.EaseType.In);
	}

	// A scale. In: from 0 to past full size, then back to 1. Out: from 1 it swells,
	// then shrinks to 0. Amount is how far past 1 it gets: 0.2 is a fifth bigger.
	public static float Bulge(float progress, float amount, bool entering)
	{
		float peak = 1 + amount;
		if (entering)
		{
			float rise = 1 - SwellShare;
			return progress < rise
				? Interpolate(0, peak, progress / rise, Tween.TransitionType.Cubic, Tween.EaseType.Out)
				: Interpolate(peak, 1, (progress - rise) / SwellShare, Tween.TransitionType.Sine,
					Tween.EaseType.InOut);
		}

		return progress < SwellShare
			? Interpolate(1, peak, progress / SwellShare, Tween.TransitionType.Sine,
				Tween.EaseType.InOut)
			: Interpolate(peak, 0, (progress - SwellShare) / (1 - SwellShare),
				Tween.TransitionType.Cubic, Tween.EaseType.In);
	}
}
