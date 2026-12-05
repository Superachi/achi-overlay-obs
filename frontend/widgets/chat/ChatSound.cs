using Godot;

// The sounds of one chat widget and when they play, saved in its section of the
// layout file. A Godot object, so the edit history can change its properties by name.
public partial class ChatSound : RefCounted
{
	public const float MaxQuiet = 300;
	public const int MaxLetterEvery = 20;

	private float _quiet;
	private int _letterEvery = 1;
	// When the last message popped in, in ms since the start, or null.
	private ulong? _lastMessage;

	// For a message popping in.
	public SoundSettings Enter { get; } = new("sound");
	// For each letter the typewriter types.
	public SoundSettings Letter { get; } = new("letter_sound");

	// The message sound only plays this many seconds or more after the last message,
	// or always with 0.
	public float Quiet
	{
		get => _quiet;
		set => _quiet = Mathf.Clamp(value, 0, MaxQuiet);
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
		bool wasQuiet = _lastMessage is not ulong last || now - last >= Quiet * 1000;
		// Every message counts, also a silent one.
		_lastMessage = now;
		if (wasQuiet && Enter.FileName != "")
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
		Quiet = file.GetValue(section, "sound_quiet", Quiet).AsSingle();
		LetterEvery = file.GetValue(section, "letter_sound_every", LetterEvery).AsInt32();
	}

	public void Save(ConfigFile file, string section)
	{
		Enter.Save(file, section);
		Letter.Save(file, section);
		file.SetValue(section, "sound_quiet", Quiet);
		file.SetValue(section, "letter_sound_every", LetterEvery);

		// The deprecated cooldown, still in older layout files.
		if (file.HasSectionKey(section, "sound_cooldown"))
			file.EraseSectionKey(section, "sound_cooldown");
	}
}
