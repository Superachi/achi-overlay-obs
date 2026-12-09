using Godot;

// A dialogue widget's own settings: timing and queue. Its looks are a ChatStyle. A Godot
// object, so the edit history can change its properties by name.
public partial class DialogueSettings : RefCounted
{
	public const float MaxBaseTime = 60;
	public const float DefaultBaseTime = 2;
	public const float MaxTimePerLetter = 1;
	public const float DefaultTimePerLetter = 0.06f;
	// A message has to be there long enough to be seen.
	public const float LeastTime = 0.5f;
	public const float MostTime = 120;
	public const float DefaultMinTime = 2;
	public const float DefaultMaxTime = 12;
	public const int LeastQueue = 1;
	public const int MostQueue = 100;
	public const int DefaultMaxQueue = 20;

	private float _baseTime = DefaultBaseTime;
	private float _timePerLetter = DefaultTimePerLetter;
	private float _minTime = DefaultMinTime;
	private float _maxTime = DefaultMaxTime;
	private int _maxQueue = DefaultMaxQueue;

	// Seconds every message gets, plus TimePerLetter for each of its letters.
	public float BaseTime
	{
		get => _baseTime;
		set => _baseTime = Mathf.Clamp(value, 0, MaxBaseTime);
	}

	public float TimePerLetter
	{
		get => _timePerLetter;
		set => _timePerLetter = Mathf.Clamp(value, 0, MaxTimePerLetter);
	}

	// The sum is kept between these.
	public float MinTime
	{
		get => _minTime;
		set => _minTime = Mathf.Clamp(value, LeastTime, MostTime);
	}

	public float MaxTime
	{
		get => _maxTime;
		set => _maxTime = Mathf.Clamp(value, LeastTime, MostTime);
	}

	// The most messages waiting, not counting the one shown.
	public int MaxQueue
	{
		get => _maxQueue;
		set => _maxQueue = Mathf.Clamp(value, LeastQueue, MostQueue);
	}

	// The box leaves while there is nothing to show.
	public bool HideWhenEmpty { get; set; } = true;

	// Values missing from the file keep what is already here.
	public void Load(ConfigFile file, string section)
	{
		BaseTime = file.GetValue(section, "base_time", BaseTime).AsSingle();
		TimePerLetter = file.GetValue(section, "time_per_letter", TimePerLetter).AsSingle();
		MinTime = file.GetValue(section, "min_time", MinTime).AsSingle();
		MaxTime = file.GetValue(section, "max_time", MaxTime).AsSingle();
		MaxQueue = file.GetValue(section, "max_queue", MaxQueue).AsInt32();
		HideWhenEmpty = file.GetValue(section, "hide_when_empty", HideWhenEmpty).AsBool();
	}

	public void Save(ConfigFile file, string section)
	{
		file.SetValue(section, "base_time", BaseTime);
		file.SetValue(section, "time_per_letter", TimePerLetter);
		file.SetValue(section, "min_time", MinTime);
		file.SetValue(section, "max_time", MaxTime);
		file.SetValue(section, "max_queue", MaxQueue);
		// The removed pause between messages, in layouts saved before.
		if (file.HasSectionKey(section, "gap"))
			file.EraseSectionKey(section, "gap");
		file.SetValue(section, "hide_when_empty", HideWhenEmpty);
	}
}
