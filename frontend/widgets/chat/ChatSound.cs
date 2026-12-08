using Godot;

// The sounds of one chat widget and when they play, saved in its section of the
// layout file. A Godot object, so the edit history can change its properties by name.
public partial class ChatSound : RefCounted
{
	public const float MaxQuiet = 300;

	private float _quiet;
	// When the last message popped in, in ms since the start, or null.
	private ulong? _lastMessage;

	// For a message popping in.
	public SoundSettings Enter { get; } = new("sound");

	// The message sound only plays this many seconds or more after the last message,
	// or always with 0.
	public float Quiet
	{
		get => _quiet;
		set => _quiet = Mathf.Clamp(value, 0, MaxQuiet);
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

	// Values missing from the file keep what is already here.
	public void Load(ConfigFile file, string section)
	{
		Enter.Load(file, section);
		Quiet = file.GetValue(section, "sound_quiet", Quiet).AsSingle();
	}

	public void Save(ConfigFile file, string section)
	{
		Enter.Save(file, section);
		file.SetValue(section, "sound_quiet", Quiet);

		// The deprecated cooldown, still in older layout files.
		if (file.HasSectionKey(section, "sound_cooldown"))
			file.EraseSectionKey(section, "sound_cooldown");
	}
}
