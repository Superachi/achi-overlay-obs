using Godot;

// How a Typewriter types, and the sound it makes. A Godot object, so the edit history can
// change its properties by name.
public partial class TypewriterStyle : RefCounted
{
	public const float MaxSpeed = 100;
	public const float MaxBobHeight = 20;
	public const float MaxBobDelay = 0.5f;
	public const float DefaultBobDelay = 0.04f;
	public const float MaxBobSpeed = 20;
	public const float DefaultBobSpeed = 4;
	public const int MaxSoundEvery = 20;

	private float _speed;
	private int _untypedLetters;
	private float _bobHeight;
	private float _bobDelay = DefaultBobDelay;
	private float _bobSpeed = DefaultBobSpeed;
	private int _soundEvery = 1;

	// Letters a second, or 0 to show a text all at once.
	public float Speed
	{
		get => _speed;
		set => _speed = Mathf.Clamp(value, 0, MaxSpeed);
	}

	// An Untyped.
	public int UntypedLetters
	{
		get => _untypedLetters;
		set => _untypedLetters = Mathf.Clamp(value, 0, (int)Untyped.Binary);
	}

	// How many pixels each letter hops, or 0 for none.
	public float BobHeight
	{
		get => _bobHeight;
		set => _bobHeight = Mathf.Clamp(value, 0, MaxBobHeight);
	}

	// Seconds between letters' hops, while not typing.
	public float BobDelay
	{
		get => _bobDelay;
		set => _bobDelay = Mathf.Clamp(value, 0, MaxBobDelay);
	}

	// A higher speed makes each hop shorter: at 1 it takes a second.
	public float BobSpeed
	{
		get => _bobSpeed;
		set => _bobSpeed = Mathf.Clamp(value, 1, MaxBobSpeed);
	}

	// For each letter typed.
	public SoundSettings Sound { get; } = new("letter_sound");

	// The sound plays for the first letter of a text, and each this many on.
	public int SoundEvery
	{
		get => _soundEvery;
		set => _soundEvery = Mathf.Clamp(value, 1, MaxSoundEvery);
	}

	// A typewriter got from one number of letters to another.
	public void PlayForLetters(int from, int to)
	{
		if (Every.Reached(from, to, SoundEvery))
			Sounds.Play(Sound);
	}

	// Values missing from the file keep what is already here.
	public void Load(ConfigFile file, string section)
	{
		Speed = file.GetValue(section, "typewriter_speed", Speed).AsSingle();
		UntypedLetters = file.GetValue(section, "typewriter_untyped", UntypedLetters).AsInt32();
		BobHeight = file.GetValue(section, "bob_height", BobHeight).AsSingle();
		BobDelay = file.GetValue(section, "bob_delay", BobDelay).AsSingle();
		BobSpeed = file.GetValue(section, "bob_speed", BobSpeed).AsSingle();
		Sound.Load(file, section);
		SoundEvery = file.GetValue(section, "letter_sound_every", SoundEvery).AsInt32();
	}

	public void Save(ConfigFile file, string section)
	{
		file.SetValue(section, "typewriter_speed", Speed);
		file.SetValue(section, "typewriter_untyped", UntypedLetters);
		file.SetValue(section, "bob_height", BobHeight);
		file.SetValue(section, "bob_delay", BobDelay);
		file.SetValue(section, "bob_speed", BobSpeed);
		Sound.Save(file, section);
		file.SetValue(section, "letter_sound_every", SoundEvery);
	}
}
