using Godot;

// Each letter drifts smoothly around its place, never further than the radius.
public partial class WobbleEffect : LetterEffect
{
	// Two turns added up, in opposite directions: a wide one and a smaller, slower one.
	// Together they stay within 1, and as the wide one is always faster, never stop.
	private const float WideShare = 0.65f;
	private const double SmallPace = -0.73;
	// How eagerly a following letter closes in on its spot on the path, a second.
	private const double FollowRate = 6;

	private readonly TextAnimation _settings;

	// Godot needs a constructor without parameters.
	public WobbleEffect() : this(new TextAnimation()) { }

	public WobbleEffect(TextAnimation settings)
	{
		_settings = settings;
	}

	protected override void Apply(CharFXTransform charFX)
	{
		if (!_settings.Wobble || !_settings.WobbleFollow)
			ForgetFollowed();
		if (!_settings.Wobble)
			return;

		double turn = Mathf.Tau * _settings.WobbleSpeed
			* (Age - charFX.RelativeIndex * _settings.WobbleDelay);
		Vector2 drift = Vector2.FromAngle((float)turn) * WideShare
			+ Vector2.FromAngle((float)(turn * SmallPace)) * (1 - WideShare);
		Vector2 target = drift * _settings.WobbleRadius;
		charFX.Offset += _settings.WobbleFollow ? Follow(charFX.RelativeIndex, target, FollowRate)
			: target;
	}
}
