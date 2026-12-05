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
		PropertyName.RandomPitch, PropertyName.RandomVolume, PropertyName.MaxVoices,
		PropertyName.RandomPitchOn, PropertyName.RandomVolumeOn,
	];

	// The keys in the layout file. The volume's is older than the others.
	private readonly string _key;
	private readonly string _volumeKey;
	private float _volume = 1;
	private float _pitch = 1;
	private Vector2 _randomPitch = Vector2.One;
	private Vector2 _randomVolume = Vector2.One;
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

	// While on, each play takes a number from the range instead of the single one.
	public bool RandomPitchOn { get; set; }
	public bool RandomVolumeOn { get; set; }

	// Lowest and highest.
	public Vector2 RandomPitch
	{
		get => _randomPitch;
		set => _randomPitch = Range(value, MinPitch, MaxPitch);
	}

	// The same for the volume.
	public Vector2 RandomVolume
	{
		get => _randomVolume;
		set => _randomVolume = Range(value, 0, 1);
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
		RandomPitch = file.GetValue(section, $"{_key}_random_pitch", RandomPitch).AsVector2();
		RandomVolume = file.GetValue(section, $"{_key}_random_volume", RandomVolume).AsVector2();
		MaxVoices = file.GetValue(section, $"{_key}_max_voices", MaxVoices).AsInt32();
		// Files from before the switches only have the ranges: on if one was set.
		RandomPitchOn = file.GetValue(section, $"{_key}_random_pitch_on",
			RandomPitch != Vector2.One).AsBool();
		RandomVolumeOn = file.GetValue(section, $"{_key}_random_volume_on",
			RandomVolume != Vector2.One).AsBool();
	}

	public void Save(ConfigFile file, string section)
	{
		file.SetValue(section, _key, FileName);
		file.SetValue(section, _volumeKey, Volume);
		file.SetValue(section, $"{_key}_pitch", Pitch);
		file.SetValue(section, $"{_key}_random_pitch", RandomPitch);
		file.SetValue(section, $"{_key}_random_volume", RandomVolume);
		file.SetValue(section, $"{_key}_max_voices", MaxVoices);
		file.SetValue(section, $"{_key}_random_pitch_on", RandomPitchOn);
		file.SetValue(section, $"{_key}_random_volume_on", RandomVolumeOn);
	}

	// Within the limits, and the lowest not above the highest.
	private static Vector2 Range(Vector2 range, float min, float max)
	{
		float low = Mathf.Clamp(range.X, min, max);
		return new Vector2(low, Mathf.Clamp(range.Y, low, max));
	}
}
