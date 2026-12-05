using Godot;

// How the size changes during a motion. Bulge overshoots past full size on the way
// in, and swells before shrinking away on the way out.
public enum SizeEffect { None, Grow, Bulge }

// The settings of how something enters, or of how it leaves. Fade, a size effect and
// slide can be combined. A Godot object, so the edit history can change its
// properties by name.
public partial class Motion : RefCounted
{
	public const float MinDuration = 0.05f;
	public const float MaxDuration = 5;
	public const float DefaultDuration = 0.4f;
	public const float MaxBulge = 1;
	public const float MinBulge = 0.05f;
	public const float DefaultBulge = 0.2f;
	public const float MaxSlideDistance = 1920;
	public const float DefaultSlideDistance = 200;

	// Keys in the layout file start with this: "enter" or "exit".
	private readonly string _prefix;

	// Godot needs a constructor without parameters.
	public Motion() : this("enter") { }

	public Motion(string prefix)
	{
		_prefix = prefix;
		Sound = new SoundSettings($"{prefix}_sound");
	}

	// In seconds.
	public float Duration { get; set; } = DefaultDuration;
	public bool Fade { get; set; }
	// Moves at one speed all the way, instead of easing to a stop or away from it.
	public bool ConstantSpeed { get; set; }
	// A SizeEffect.
	public int Size { get; set; }
	public float BulgeAmount { get; set; } = DefaultBulge;
	// A SlideSide: where it comes from, or goes to.
	public int SlideFrom { get; set; }
	public float SlideDistance { get; set; } = DefaultSlideDistance;
	// Played when this motion starts. Cleanup only keeps sounds under keys it knows.
	public SoundSettings Sound { get; }

	// Whether anything is to be seen of it. Without, there is nothing to wait for.
	public bool HasEffect => Fade || Size != (int)SizeEffect.None
		|| SlideFrom != (int)SlideSide.None;

	// Values missing from the file keep what is already here.
	public void Load(ConfigFile file, string section)
	{
		Duration = Mathf.Clamp(file.GetValue(section, $"{_prefix}_duration", Duration).AsSingle(),
			MinDuration, MaxDuration);
		Fade = file.GetValue(section, $"{_prefix}_fade", Fade).AsBool();
		ConstantSpeed = file.GetValue(section, $"{_prefix}_constant_speed", ConstantSpeed).AsBool();
		int size = file.GetValue(section, $"{_prefix}_size", Size).AsInt32();
		Size = Mathf.Clamp(size, 0, (int)SizeEffect.Bulge);
		BulgeAmount = Mathf.Clamp(
			file.GetValue(section, $"{_prefix}_bulge_amount", BulgeAmount).AsSingle(),
			MinBulge, MaxBulge);
		int side = file.GetValue(section, $"{_prefix}_slide_from", SlideFrom).AsInt32();
		SlideFrom = Mathf.Clamp(side, 0, (int)SlideSide.Bottom);
		SlideDistance = Mathf.Clamp(
			file.GetValue(section, $"{_prefix}_slide_distance", SlideDistance).AsSingle(),
			0, MaxSlideDistance);
		Sound.Load(file, section);
	}

	public void Save(ConfigFile file, string section)
	{
		file.SetValue(section, $"{_prefix}_duration", Duration);
		file.SetValue(section, $"{_prefix}_fade", Fade);
		file.SetValue(section, $"{_prefix}_constant_speed", ConstantSpeed);
		file.SetValue(section, $"{_prefix}_size", Size);
		file.SetValue(section, $"{_prefix}_bulge_amount", BulgeAmount);
		file.SetValue(section, $"{_prefix}_slide_from", SlideFrom);
		file.SetValue(section, $"{_prefix}_slide_distance", SlideDistance);
		Sound.Save(file, section);
	}
}
