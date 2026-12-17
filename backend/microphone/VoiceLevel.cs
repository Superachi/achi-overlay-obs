using System;
using Godot;

// Turns a microphone's raw level into "is someone speaking" and how hard (issue #102): the
// level is smoothed with an attack (how fast it rises) and a release (how fast it falls),
// and counts as speaking above the threshold, until it is a margin below it. No nodes and
// no logging, so any widget that reacts to volume can use it, and it can be tested alone.
public class VoiceLevel
{
	// Speaking stops once the level is this far below the threshold, against flicker.
	public const float StopMargin = 3;
	// The least that full motion lies above the threshold, in dB.
	public const float LeastSpan = 3;
	// How much the smoothed level has to rise, in dB, for a new sound to kick, and how far it
	// must have dipped from its peak first, so one rising sound kicks only once.
	private const float KickStep = 6;
	private const float DipStep = 3;

	// What the smoothing and the amount follow. Set them before Add.
	public float ThresholdDb { get; set; } = -40;
	// Milliseconds the level takes to rise and to fall (about 63% of the way). 0 is instant.
	public float AttackMs { get; set; } = 40;
	public float ReleaseMs { get; set; } = 250;
	// The level that gives an Amount of 1.
	public float FullDb { get; set; } = -12;

	private float _lowest = AudioLevel.Floor;
	private float _peak = AudioLevel.Floor;
	// False from a kick until the level has dipped, as between two words.
	private bool _armed = true;

	// The smoothed level in dBFS.
	public float LevelDb { get; private set; } = AudioLevel.Floor;
	public bool Speaking { get; private set; }

	// 0 while not speaking, then 0 to 1: from the threshold up to FullDb.
	public float Amount { get; private set; }

	// True for the one Add in which a new sound began: speaking started, or the level
	// rose by a set step since it last fell.
	public bool Kicked { get; private set; }

	// How loud the sound that kicked is, 0 to 1 as Amount, from the level as it came in:
	// the smoothed level is still rising when the kick happens.
	public float KickAmount { get; private set; }

	public void Add(float rawDb, double delta)
	{
		float target = Mathf.Clamp(rawDb, AudioLevel.Floor, 0);
		float time = (target > LevelDb ? AttackMs : ReleaseMs) / 1000f;
		LevelDb = time <= 0
			? target
			: LevelDb + (target - LevelDb) * (1 - (float)Math.Exp(-delta / time));

		bool wasSpeaking = Speaking;
		if (!Speaking && LevelDb >= ThresholdDb)
			Speaking = true;
		else if (Speaking && LevelDb < ThresholdDb - StopMargin)
			Speaking = false;

		float span = Mathf.Max(FullDb - ThresholdDb, LeastSpan);
		Amount = Speaking ? Mathf.Clamp((LevelDb - ThresholdDb) / span, 0, 1) : 0;

		// A dip after the peak re-arms it, and the rise is counted from the dip.
		if (!_armed && LevelDb < _peak - DipStep)
		{
			_armed = true;
			_lowest = LevelDb;
		}

		_lowest = Mathf.Min(_lowest, LevelDb);
		Kicked = Speaking && (!wasSpeaking || _armed && LevelDb - _lowest >= KickStep);
		if (Kicked)
		{
			_armed = false;
			KickAmount = Mathf.Clamp((target - ThresholdDb) / span, 0, 1);
		}

		_peak = Kicked || LevelDb > _peak ? LevelDb : _peak;
	}

	// Silent, as when the microphone can't be read.
	public void Reset()
	{
		LevelDb = AudioLevel.Floor;
		Speaking = false;
		Amount = 0;
		Kicked = false;
		KickAmount = 0;
		_lowest = AudioLevel.Floor;
		_peak = AudioLevel.Floor;
		_armed = true;
	}
}
