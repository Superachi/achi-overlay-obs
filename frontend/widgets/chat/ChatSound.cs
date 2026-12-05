using Godot;

// The sounds of one chat widget and when they play, saved in its section of the
// layout file. A Godot object, so the edit history can change its properties by name.
public partial class ChatSound : RefCounted
{
	public const float MaxCooldown = 300;
	public const int MaxLetterEvery = 20;

	private float _cooldown;
	private int _letterEvery = 1;
	// When the message sound last played, in ms since the start, or null.
	private ulong? _played;

	// For a message popping in.
	public SoundSettings Enter { get; } = new("sound");
	// For each letter the typewriter types.
	public SoundSettings Letter { get; } = new("letter_sound");

	// Seconds after the message sound in which it stays silent, or 0 for none.
	public float Cooldown
	{
		get => _cooldown;
		set => _cooldown = Mathf.Clamp(value, 0, MaxCooldown);
	}

	// The letter sound plays for the first letter of a message, and each this many on.
	public int LetterEvery
	{
		get => _letterEvery;
		set => _letterEvery = Mathf.Clamp(value, 1, MaxLetterEvery);
	}

	// A message popped in.
	public void PlayForMessage()
	{
		ulong now = Time.GetTicksMsec();
		// Silent messages don't start the wait anew.
		if (Enter.FileName == "" || (_played is ulong last && now - last < Cooldown * 1000))
			return;

		_played = now;
		Sounds.Play(Enter);
	}

	// A message's typewriter got from one number of letters to another.
	public void PlayForLetters(int from, int to)
	{
		// The first letter from "from" on that has a sound, counting from 0.
		int next = (from + LetterEvery - 1) / LetterEvery * LetterEvery;
		if (next < to)
			Sounds.Play(Letter);
	}

	// Values missing from the file keep what is already here.
	public void Load(ConfigFile file, string section)
	{
		Enter.Load(file, section);
		Letter.Load(file, section);
		Cooldown = file.GetValue(section, "sound_cooldown", Cooldown).AsSingle();
		LetterEvery = file.GetValue(section, "letter_sound_every", LetterEvery).AsInt32();
	}

	public void Save(ConfigFile file, string section)
	{
		Enter.Save(file, section);
		Letter.Save(file, section);
		file.SetValue(section, "sound_cooldown", Cooldown);
		file.SetValue(section, "letter_sound_every", LetterEvery);
	}
}
