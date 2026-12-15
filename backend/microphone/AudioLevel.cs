using System;
using Godot;

// Turns stereo samples into a loudness: average (RMS) level of the louder channel, in dBFS
// from Floor to 0. Keeps the smoothed level and a peak marker that lingers. No nodes and
// no logging, so it can be tested on its own.
public class AudioLevel
{
	// Quietest value, shown as empty.
	public const float Floor = -60;
	// How fast the level and then the peak fall, in dB per second.
	private const float LevelFall = 90;
	private const float PeakFall = 40;
	// How long the peak stays before it starts to fall.
	private const double PeakHold = 1;

	private double _holdLeft;

	// Rises at once, falls smoothly.
	public float LevelDb { get; private set; } = Floor;
	public float PeakDb { get; private set; } = Floor;
	// The level of the latest samples as they came, without smoothing.
	public float RawDb { get; private set; } = Floor;
	// Whether the last samples held anything but exact digital silence.
	public bool HadSound { get; private set; }

	// The samples since the last call, and the seconds since then. None is fine.
	public void Add(ReadOnlySpan<Vector2> samples, double delta)
	{
		float raw = Measure(samples, out bool sound);
		if (samples.Length > 0)
		{
			HadSound = sound;
			RawDb = raw;
		}

		LevelDb = Mathf.Max(raw, LevelDb - LevelFall * (float)delta);

		if (LevelDb >= PeakDb)
		{
			PeakDb = LevelDb;
			_holdLeft = PeakHold;
			return;
		}

		_holdLeft -= delta;
		if (_holdLeft <= 0)
			PeakDb = Mathf.Max(LevelDb, PeakDb - PeakFall * (float)delta);
	}

	// Back to silent, as when the microphone is closed.
	public void Reset()
	{
		LevelDb = Floor;
		PeakDb = Floor;
		RawDb = Floor;
		HadSound = false;
		_holdLeft = 0;
	}

	// The RMS of the louder channel, in dBFS. Floor for no samples.
	public static float Measure(ReadOnlySpan<Vector2> samples, out bool sound)
	{
		sound = false;
		if (samples.Length == 0)
			return Floor;

		double left = 0;
		double right = 0;
		foreach (Vector2 sample in samples)
		{
			left += sample.X * sample.X;
			right += sample.Y * sample.Y;
			sound |= sample.X != 0 || sample.Y != 0;
		}

		double rms = Math.Sqrt(Math.Max(left, right) / samples.Length);
		if (rms <= 0)
			return Floor;

		return Mathf.Clamp((float)(20 * Math.Log10(rms)), Floor, 0);
	}
}
