using Godot;

// The settings of how a card enters, or of how it leaves. A speed of 0 turns that part off.
// A Godot object, so the edit history can change its properties by name.
public partial class ChatMotion : RefCounted
{
	public const float MaxSpeed = 40;
	public const float MaxSlideDistance = 1000;
	public const float DefaultSlideDistance = 200;
	public const float DefaultSlideSpeed = 15;

	public float Grow { get; set; }
	// A SlideSide: where the card comes from, or goes to.
	public int SlideFrom { get; set; }
	public float SlideDistance { get; set; } = DefaultSlideDistance;
	public float SlideSpeed { get; set; } = DefaultSlideSpeed;
	public float Fade { get; set; }

	// Values missing from the file keep what is already here. Prefix is "enter" or "leave".
	public void Load(ConfigFile file, string section, string prefix)
	{
		Grow = Number(file, section, $"{prefix}_grow", Grow, 0, MaxSpeed);
		int side = file.GetValue(section, $"{prefix}_slide_from", SlideFrom).AsInt32();
		SlideFrom = Mathf.Clamp(side, 0, (int)SlideSide.Bottom);
		SlideDistance = Number(file, section, $"{prefix}_slide_distance", SlideDistance,
			0, MaxSlideDistance);
		SlideSpeed = Number(file, section, $"{prefix}_slide_speed", SlideSpeed, 1, MaxSpeed);
		Fade = Number(file, section, $"{prefix}_fade", Fade, 0, MaxSpeed);
	}

	public void Save(ConfigFile file, string section, string prefix)
	{
		file.SetValue(section, $"{prefix}_grow", Grow);
		file.SetValue(section, $"{prefix}_slide_from", SlideFrom);
		file.SetValue(section, $"{prefix}_slide_distance", SlideDistance);
		file.SetValue(section, $"{prefix}_slide_speed", SlideSpeed);
		file.SetValue(section, $"{prefix}_fade", Fade);
	}

	private static float Number(ConfigFile file, string section, string key, float fallback,
		float min, float max)
	{
		return Mathf.Clamp(file.GetValue(section, key, fallback).AsSingle(), min, max);
	}
}

// The side a card slides from or to, in the order the settings list them.
public enum SlideSide { None, Left, Right, Top, Bottom }
