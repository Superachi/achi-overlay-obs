using Godot;

// Each letter rocks around its own middle.
public partial class WiggleEffect : LetterEffect
{
	private readonly TextAnimation _settings;

	// Godot needs a constructor without parameters.
	public WiggleEffect() : this(new TextAnimation()) { }

	public WiggleEffect(TextAnimation settings)
	{
		_settings = settings;
	}

	protected override void Apply(CharFXTransform charFX)
	{
		if (!_settings.Wiggle)
			return;

		double swing = Phase(charFX.RelativeIndex, _settings.WiggleDelay, _settings.WiggleSpeed);
		float angle = Mathf.DegToRad(_settings.WiggleAngle) * (float)swing;
		Transform(charFX, angle, 1);
	}
}
