using Godot;

// The settings of a PNGTuber widget (issue #102) apart from its pictures and transitions:
// the voice, the motions and the blink. A Godot object, so the edit history can change its
// properties by name. Saved in the widget's section as "pngtuber_*".
public partial class PngTuberStyle : RefCounted
{
	public const float DefaultThresholdDb = -40;
	public const float DefaultAttackMs = 40;
	public const float DefaultReleaseMs = 250;
	public const float DefaultFullDb = -12;
	public const float MaxAttackMs = 1000;
	public const float MaxReleaseMs = 2000;
	public const float MaxStrength = 3;
	public const float DefaultBounciness = 0.5f;
	public const float DefaultSwaySpeed = 1;
	public const float MaxSwaySpeed = 5;
	public const float DefaultBlinkMin = 2;
	public const float DefaultBlinkMax = 6;
	public const float MaxBlinkWait = 30;
	public const float DefaultBlinkMs = 120;
	public const float MaxBlinkMs = 1000;
	public const float DefaultPivotX = 50;
	public const float DefaultPivotY = 100;

	// Values of MotionSize and Pivot, which are saved as numbers.
	public const int FollowsVolume = 0;
	public const int Fixed = 1;
	public const int BottomMiddle = 0;
	public const int Center = 1;
	public const int Custom = 2;

	private float _thresholdDb = DefaultThresholdDb;
	private float _attackMs = DefaultAttackMs;
	private float _releaseMs = DefaultReleaseMs;
	private float _fullDb = DefaultFullDb;
	private float _hop;
	private float _bounciness = DefaultBounciness;
	private float _wiggle;
	private float _squash;
	private float _shake;
	private int _motionSize;
	private int _pivot;
	private float _pivotX = DefaultPivotX;
	private float _pivotY = DefaultPivotY;
	private float _sway;
	private float _swaySpeed = DefaultSwaySpeed;
	private float _blinkMin = DefaultBlinkMin;
	private float _blinkMax = DefaultBlinkMax;
	private float _blinkMs = DefaultBlinkMs;

	// Voice. Speaking starts at the threshold, in dBFS. Attack and release are milliseconds.
	public float ThresholdDb { get => _thresholdDb; set => _thresholdDb = Mathf.Clamp(value, AudioLevel.Floor, 0); }
	public float AttackMs { get => _attackMs; set => _attackMs = Mathf.Clamp(value, 0, MaxAttackMs); }
	public float ReleaseMs { get => _releaseMs; set => _releaseMs = Mathf.Clamp(value, 0, MaxReleaseMs); }
	// The level that gives full motion.
	public float FullMotionDb { get => _fullDb; set => _fullDb = Mathf.Clamp(value, AudioLevel.Floor, 0); }

	// Motion strengths: 0 is off, 1 is the usual size.
	public float Hop { get => _hop; set => _hop = Strength(value); }
	// 0 lands flat, 1 bounces a few times.
	public float Bounciness { get => _bounciness; set => _bounciness = Mathf.Clamp(value, 0, 1); }
	public float Wiggle { get => _wiggle; set => _wiggle = Strength(value); }
	public float Squash { get => _squash; set => _squash = Strength(value); }
	public float Shake { get => _shake; set => _shake = Strength(value); }

	// FollowsVolume or Fixed.
	public int MotionSize { get => _motionSize; set => _motionSize = Mathf.Clamp(value, FollowsVolume, Fixed); }

	// BottomMiddle, Center or Custom; Custom is PivotX and PivotY, in % of the box.
	public int Pivot { get => _pivot; set => _pivot = Mathf.Clamp(value, BottomMiddle, Custom); }
	public float PivotX { get => _pivotX; set => _pivotX = Mathf.Clamp(value, -100, 200); }
	public float PivotY { get => _pivotY; set => _pivotY = Mathf.Clamp(value, -100, 200); }

	// Runs all the time, voice or not.
	public float Sway { get => _sway; set => _sway = Strength(value); }
	public float SwaySpeed { get => _swaySpeed; set => _swaySpeed = Mathf.Clamp(value, 0.1f, MaxSwaySpeed); }

	// The blink: seconds between blinks, as a lowest and highest, and how long it lasts.
	public bool Blink { get; set; }
	public float BlinkMin { get => _blinkMin; set => _blinkMin = Mathf.Clamp(value, 0.1f, MaxBlinkWait); }
	public float BlinkMax { get => _blinkMax; set => _blinkMax = Mathf.Clamp(value, 0.1f, MaxBlinkWait); }
	public float BlinkMs { get => _blinkMs; set => _blinkMs = Mathf.Clamp(value, 20, MaxBlinkMs); }

	// Where the pivot is, in the box's own pixels.
	public Vector2 PivotPoint(Vector2 box)
	{
		return Pivot switch
		{
			Center => box / 2,
			Custom => new Vector2(box.X * PivotX / 100, box.Y * PivotY / 100),
			_ => new Vector2(box.X / 2, box.Y),
		};
	}

	// Values missing from the file keep what is already here.
	public void Load(ConfigFile file, string section)
	{
		ThresholdDb = Read(file, section, "threshold", ThresholdDb);
		AttackMs = Read(file, section, "attack", AttackMs);
		ReleaseMs = Read(file, section, "release", ReleaseMs);
		FullMotionDb = Read(file, section, "full_motion", FullMotionDb);
		Hop = Read(file, section, "hop", Hop);
		Bounciness = Read(file, section, "bounciness", Bounciness);
		Wiggle = Read(file, section, "wiggle", Wiggle);
		Squash = Read(file, section, "squash", Squash);
		Shake = Read(file, section, "shake", Shake);
		MotionSize = file.GetValue(section, "pngtuber_motion_size", MotionSize).AsInt32();
		Pivot = file.GetValue(section, "pngtuber_pivot", Pivot).AsInt32();
		PivotX = Read(file, section, "pivot_x", PivotX);
		PivotY = Read(file, section, "pivot_y", PivotY);
		Sway = Read(file, section, "sway", Sway);
		SwaySpeed = Read(file, section, "sway_speed", SwaySpeed);
		Blink = file.GetValue(section, "pngtuber_blink", Blink).AsBool();
		BlinkMin = Read(file, section, "blink_min", BlinkMin);
		BlinkMax = Read(file, section, "blink_max", BlinkMax);
		BlinkMs = Read(file, section, "blink_ms", BlinkMs);
	}

	public void Save(ConfigFile file, string section)
	{
		file.SetValue(section, "pngtuber_threshold", ThresholdDb);
		file.SetValue(section, "pngtuber_attack", AttackMs);
		file.SetValue(section, "pngtuber_release", ReleaseMs);
		file.SetValue(section, "pngtuber_full_motion", FullMotionDb);
		file.SetValue(section, "pngtuber_hop", Hop);
		file.SetValue(section, "pngtuber_bounciness", Bounciness);
		file.SetValue(section, "pngtuber_wiggle", Wiggle);
		file.SetValue(section, "pngtuber_squash", Squash);
		file.SetValue(section, "pngtuber_shake", Shake);
		file.SetValue(section, "pngtuber_motion_size", MotionSize);
		file.SetValue(section, "pngtuber_pivot", Pivot);
		file.SetValue(section, "pngtuber_pivot_x", PivotX);
		file.SetValue(section, "pngtuber_pivot_y", PivotY);
		file.SetValue(section, "pngtuber_sway", Sway);
		file.SetValue(section, "pngtuber_sway_speed", SwaySpeed);
		file.SetValue(section, "pngtuber_blink", Blink);
		file.SetValue(section, "pngtuber_blink_min", BlinkMin);
		file.SetValue(section, "pngtuber_blink_max", BlinkMax);
		file.SetValue(section, "pngtuber_blink_ms", BlinkMs);
	}

	private static float Strength(float value) => Mathf.Clamp(value, 0, MaxStrength);

	private static float Read(ConfigFile file, string section, string key, float fallback) =>
		file.GetValue(section, $"pngtuber_{key}", fallback).AsSingle();
}
