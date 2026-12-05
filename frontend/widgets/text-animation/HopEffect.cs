using Godot;

// Each letter hops, one after the other, then they rest and start again.
public partial class HopEffect : LetterEffect
{
	private readonly TextAnimation _settings;

	// Godot needs a constructor without parameters.
	public HopEffect() : this(new TextAnimation()) { }

	public HopEffect(TextAnimation settings)
	{
		_settings = settings;
	}

	protected override void Apply(CharFXTransform charFX)
	{
		if (!_settings.Hop)
			return;

		double hop = 1 / _settings.HopSpeed;
		double wave = Count * _settings.HopDelay + hop + _settings.HopPause;
		double since = Age % wave - charFX.RelativeIndex * _settings.HopDelay;
		if (since <= 0 || since >= hop)
			return;

		float up = _settings.HopHeight * (float)Mathf.Sin(Mathf.Pi * since / hop);
		charFX.Offset += new Vector2(0, -up);
	}
}
