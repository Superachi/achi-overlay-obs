using Godot;

// The sounds of one chat widget and when they play, saved in its section of the
// layout file. A Godot object, so the edit history can change its properties by name.
public partial class ChatSound : RefCounted
{
	public const float MaxQuiet = 300;

	private float _quiet;
	// When the last message popped in or ended, in ms since the start, or null.
	private ulong? _lastMessage;

	// For a message popping in.
	public SoundSettings Enter { get; } = new("sound");
	// For every message, whatever came before. Only widgets that offer it set a file.
	public SoundSettings Each { get; } = new("message_sound");

	// The message sound only plays this many seconds or more after the last message,
	// or always with 0.
	public float Quiet
	{
		get => _quiet;
		set => _quiet = Mathf.Clamp(value, 0, MaxQuiet);
	}

	// A message popped in. One that takes another's place at once never counts as coming
	// after a quiet time.
	public void PlayForMessage(bool followsAnother = false)
	{
		ulong now = Time.GetTicksMsec();
		bool wasQuiet = !followsAnother
			&& (_lastMessage is not ulong last || now - last >= Quiet * 1000);
		// Every message counts, also a silent one.
		_lastMessage = now;
		if (wasQuiet && Enter.FileName != "")
			Sounds.Play(Enter);
		if (Each.FileName != "")
			Sounds.Play(Each);
	}

	// For a widget where the quiet time starts as a message ends, not as it appears.
	public void MessageEnded()
	{
		_lastMessage = Time.GetTicksMsec();
	}

	// Values missing from the file keep what is already here.
	public void Load(ConfigFile file, string section)
	{
		Enter.Load(file, section);
		Each.Load(file, section);
		Quiet = file.GetValue(section, "sound_quiet", Quiet).AsSingle();
	}

	public void Save(ConfigFile file, string section)
	{
		Enter.Save(file, section);
		Each.Save(file, section);
		file.SetValue(section, "sound_quiet", Quiet);

		// The deprecated cooldown, still in older layout files.
		if (file.HasSectionKey(section, "sound_cooldown"))
			file.EraseSectionKey(section, "sound_cooldown");
	}
}
