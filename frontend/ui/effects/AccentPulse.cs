using Godot;

// The accent colour gently pulsing towards white, as on whatever is switched on or
// being typed in. Call Update every frame and read Color.
public class AccentPulse
{
	private const float Seconds = 2;
	// How far towards white the accent gets at the top of a pulse.
	private const float Strength = 0.4f;

	private readonly SineWave _wave = new(Seconds);

	public Color Color => Palette.Accent.Lightened(_wave.Current * Strength);

	public void Update(double delta)
	{
		_wave.Update(delta);
	}

	// Back to the plain accent.
	public void Restart()
	{
		_wave.Restart();
	}
}
