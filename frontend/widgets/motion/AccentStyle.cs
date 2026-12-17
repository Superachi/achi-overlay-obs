using Godot;

// The effects an AccentPlayer can play. Saved as a number: don't reorder.
public enum AccentEffect { None, Hop, Bulge, Wobble, Wiggle, Shake, Squash }

// Settings of one short movement of a whole control, played once now and then. A Godot
// object, so the edit history can change its properties by name. Saved under "accent_*", or another prefix
// when a widget has more than one.
public partial class AccentStyle : RefCounted
{
	public const float MinStrength = 0.25f;
	public const float MaxStrength = 3;
	public const float MinDuration = 0.05f;
	public const float MaxDuration = 5;
	public const float DefaultDuration = 0.4f;

	private readonly string _prefix;
	private int _effect;
	private float _strength = 1;
	private float _duration = DefaultDuration;

	public AccentStyle() : this("accent") { }

	// prefix starts the keys in the file, such as "accent_start" for "accent_start_effect".
	public AccentStyle(string prefix)
	{
		_prefix = prefix;
	}

	// An AccentEffect.
	public int Effect
	{
		get => _effect;
		set => _effect = Mathf.Clamp(value, 0, (int)AccentEffect.Squash);
	}

	// 1 is the usual size of the movement.
	public float Strength
	{
		get => _strength;
		set => _strength = Mathf.Clamp(value, MinStrength, MaxStrength);
	}

	// Seconds.
	public float Duration
	{
		get => _duration;
		set => _duration = Mathf.Clamp(value, MinDuration, MaxDuration);
	}

	// Values missing from the file keep what is already here.
	public void Load(ConfigFile file, string section)
	{
		Effect = file.GetValue(section, $"{_prefix}_effect", Effect).AsInt32();
		Strength = file.GetValue(section, $"{_prefix}_strength", Strength).AsSingle();
		Duration = file.GetValue(section, $"{_prefix}_duration", Duration).AsSingle();
	}

	public void Save(ConfigFile file, string section)
	{
		file.SetValue(section, $"{_prefix}_effect", Effect);
		file.SetValue(section, $"{_prefix}_strength", Strength);
		file.SetValue(section, $"{_prefix}_duration", Duration);
	}
}
