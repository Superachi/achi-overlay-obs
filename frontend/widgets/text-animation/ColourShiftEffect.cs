using Godot;

// Colours that travel along the text: a rainbow, or a blend of two colours.
public partial class ColourShiftEffect : LetterEffect
{
	private readonly TextAnimation _settings;

	// Godot needs a constructor without parameters.
	public ColourShiftEffect() : this(new TextAnimation()) { }

	public ColourShiftEffect(TextAnimation settings)
	{
		_settings = settings;
	}

	protected override void Apply(CharFXTransform charFX)
	{
		// The outline is drawn in a pass of its own, with its own switch.
		bool wanted = charFX.Outline ? _settings.ShiftOutline : _settings.ShiftLetters;
		if (!_settings.ColourShift || !wanted)
			return;

		float cycle = (float)Mathf.PosMod(
			Age * _settings.ShiftSpeed - charFX.RelativeIndex * _settings.ShiftSpread, 1.0);

		// There and back, so the blend loops without a jump.
		Color colour = _settings.ShiftMode == TextAnimation.Gradient
			? _settings.ShiftFrom.Lerp(_settings.ShiftTo, 1 - Mathf.Abs(2 * cycle - 1))
			: Color.FromHsv(cycle, 1, 1);

		colour.A = charFX.Color.A;
		charFX.Color = colour;
	}
}
