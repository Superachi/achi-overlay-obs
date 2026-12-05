using Godot;

// Each letter swells and shrinks around its own middle.
public partial class BulgeEffect : LetterEffect
{
	private readonly TextAnimation _settings;

	// Godot needs a constructor without parameters.
	public BulgeEffect() : this(new TextAnimation()) { }

	public BulgeEffect(TextAnimation settings)
	{
		_settings = settings;
	}

	protected override void Apply(CharFXTransform charFX)
	{
		if (!_settings.Bulge)
			return;

		double swell = Phase(charFX.RelativeIndex, _settings.BulgeDelay, _settings.BulgeSpeed);
		Transform(charFX, 0, 1 + _settings.BulgeAmount * (float)swell);
	}
}
