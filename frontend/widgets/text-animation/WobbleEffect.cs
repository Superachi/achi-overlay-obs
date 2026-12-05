using Godot;

// Each letter drifts smoothly around its place, never further than the radius.
public partial class WobbleEffect : LetterEffect
{
	// Up and down at another pace than sideways, so the path doesn't repeat soon.
	private const double Uneven = 1.37;

	private readonly TextAnimation _settings;

	// Godot needs a constructor without parameters.
	public WobbleEffect() : this(new TextAnimation()) { }

	public WobbleEffect(TextAnimation settings)
	{
		_settings = settings;
	}

	protected override void Apply(CharFXTransform charFX)
	{
		if (!_settings.Wobble)
			return;

		int index = charFX.RelativeIndex;
		var drift = new Vector2(
			(float)Phase(index, _settings.WobbleDelay, _settings.WobbleSpeed),
			(float)Phase(index, _settings.WobbleDelay, _settings.WobbleSpeed * Uneven));
		charFX.Offset += drift.LimitLength() * _settings.WobbleRadius;
	}
}
