using Godot;

// One sound and how it is played, saved in a widget's section of the layout file.
// A Godot object, so the edit history can change its properties by name.
public partial class SoundSettings : RefCounted
{
	public const float MinPitch = 0.5f;
	public const float MaxPitch = 2;
	public const int MostVoices = 16;

	// Every property there is to change.
	public static readonly StringName[] Changeable = [
		PropertyName.FileName, PropertyName.Volume, PropertyName.Pitch,
		PropertyName.VolumeVariation, PropertyName.PitchVariation, PropertyName.MaxVoices,
	];

	// The keys in the layout file. The volume's is older than the others.
	private readonly string _key;
	private readonly string _volumeKey;
	private float _volume = 1;
	private float _pitch = 1;
	private float _volumeVariation;
	private float _pitchVariation;
	private int _maxVoices = 4;

	// Godot needs a constructor without parameters.
	public SoundSettings() : this("sound") { }

	// The file is saved under key, and the other settings under key_...
	public SoundSettings(string key, string volumeKey = null)
	{
		_key = key;
		_volumeKey = volumeKey ?? $"{key}_volume";
	}

	// A plain file name in Sounds.Folder, or empty for none. Cleanup only keeps
	// sounds under the keys it knows: see LayoutCleanup.
	public string FileName { get; set; } = "";

	// Linear, 0 to 1.
	public float Volume
	{
		get => _volume;
		set => _volume = Mathf.Clamp(value, 0, 1);
	}

	// Higher is also faster.
	public float Pitch
	{
		get => _pitch;
		set => _pitch = Mathf.Clamp(value, MinPitch, MaxPitch);
	}

	// Each play adds a random number from minus to plus this to the volume.
	public float VolumeVariation
	{
		get => _volumeVariation;
		set => _volumeVariation = Mathf.Clamp(value, 0, 1);
	}

	// The same for the pitch.
	public float PitchVariation
	{
		get => _pitchVariation;
		set => _pitchVariation = Mathf.Clamp(value, 0, 1);
	}

	// How many plays may overlap. The oldest is cut off after that.
	public int MaxVoices
	{
		get => _maxVoices;
		set => _maxVoices = Mathf.Clamp(value, 1, MostVoices);
	}

	// Values missing from the file keep what is already here.
	public void Load(ConfigFile file, string section)
	{
		FileName = file.GetValue(section, _key, FileName).AsString();
		Volume = file.GetValue(section, _volumeKey, Volume).AsSingle();
		Pitch = file.GetValue(section, $"{_key}_pitch", Pitch).AsSingle();
		VolumeVariation = file.GetValue(section, $"{_key}_volume_variation", VolumeVariation)
			.AsSingle();
		PitchVariation = file.GetValue(section, $"{_key}_pitch_variation", PitchVariation)
			.AsSingle();
		MaxVoices = file.GetValue(section, $"{_key}_max_voices", MaxVoices).AsInt32();
	}

	public void Save(ConfigFile file, string section)
	{
		file.SetValue(section, _key, FileName);
		file.SetValue(section, _volumeKey, Volume);
		file.SetValue(section, $"{_key}_pitch", Pitch);
		file.SetValue(section, $"{_key}_volume_variation", VolumeVariation);
		file.SetValue(section, $"{_key}_pitch_variation", PitchVariation);
		file.SetValue(section, $"{_key}_max_voices", MaxVoices);
	}
}
