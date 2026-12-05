using Godot;

// The sounds of one chat widget, saved in its section of the layout file.
// A Godot object, so the edit history can change its properties by name.
public partial class ChatSound : RefCounted
{
	public const float MaxCooldown = 300;
	public const int MaxLetterEvery = 20;

	private float _cooldown;
	private int _letterEvery = 1;
	// When the message sound last played, in ms since the start, or null.
	private ulong? _played;
	private float _volume = 1;
	private float _letterVolume = 1;

	// For a message popping in: a plain file name in Sounds.Folder, or empty for none.
	public string SoundFile { get; set; } = "";
	// The same for each letter the typewriter types.
	public string LetterSoundFile { get; set; } = "";

	// Linear, 0 to 1.
	public float Volume
	{
		get => _volume;
		set => _volume = Mathf.Clamp(value, 0, 1);
	}

	public float LetterVolume
	{
		get => _letterVolume;
		set => _letterVolume = Mathf.Clamp(value, 0, 1);
	}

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
		if (SoundFile == "" || (_played is ulong last && now - last < Cooldown * 1000))
			return;

		_played = now;
		Play(SoundFile, Volume);
	}

	// A message's typewriter got from one number of letters to another.
	public void PlayForLetters(int from, int to)
	{
		// The first letter from "from" on that has a sound, counting from 0.
		int next = (from + LetterEvery - 1) / LetterEvery * LetterEvery;
		if (next < to)
			Play(LetterSoundFile, LetterVolume);
	}

	// Values missing from the file keep what is already here.
	public void Load(ConfigFile file, string section)
	{
		// Cleanup only keeps sounds saved under the keys it knows: see LayoutCleanup.
		SoundFile = file.GetValue(section, "sound", SoundFile).AsString();
		Volume = file.GetValue(section, "sound_volume", Volume).AsSingle();
		Cooldown = file.GetValue(section, "sound_cooldown", Cooldown).AsSingle();
		LetterSoundFile = file.GetValue(section, "letter_sound", LetterSoundFile).AsString();
		LetterVolume = file.GetValue(section, "letter_sound_volume", LetterVolume).AsSingle();
		LetterEvery = file.GetValue(section, "letter_sound_every", LetterEvery).AsInt32();
	}

	public void Save(ConfigFile file, string section)
	{
		file.SetValue(section, "sound", SoundFile);
		file.SetValue(section, "sound_volume", Volume);
		file.SetValue(section, "sound_cooldown", Cooldown);
		file.SetValue(section, "letter_sound", LetterSoundFile);
		file.SetValue(section, "letter_sound_volume", LetterVolume);
		file.SetValue(section, "letter_sound_every", LetterEvery);
	}

	private static void Play(string file, float volume)
	{
		if (file != "")
			Sounds.Play(file, volume);
	}
}
