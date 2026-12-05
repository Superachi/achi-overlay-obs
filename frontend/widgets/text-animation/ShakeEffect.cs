using Godot;

// Each letter jumps to a new random spot near its place, many times a second.
public partial class ShakeEffect : LetterEffect
{
	private readonly TextAnimation _settings;

	// Godot needs a constructor without parameters.
	public ShakeEffect() : this(new TextAnimation()) { }

	public ShakeEffect(TextAnimation settings)
	{
		_settings = settings;
	}

	protected override void Apply(CharFXTransform charFX)
	{
		if (!_settings.Shake || _settings.ShakeFollow <= 0)
			ForgetFollowed();
		if (!_settings.Shake)
			return;

		// The same spot for a letter during one jump, also in the outline pass.
		long jump = (long)(Age * _settings.ShakeSpeed);
		uint seed = (uint)GD.Hash(new Vector2I((int)jump, charFX.RelativeIndex));
		float angle = (seed & 0xFFFF) / 65535f * Mathf.Tau;
		float distance = (seed >> 16) / 65535f * _settings.ShakeStrength;
		Vector2 target = Vector2.FromAngle(angle) * distance;
		charFX.Offset += _settings.ShakeFollow > 0
			? Follow(charFX.RelativeIndex, target, _settings.ShakeFollow)
			: target;
	}
}
