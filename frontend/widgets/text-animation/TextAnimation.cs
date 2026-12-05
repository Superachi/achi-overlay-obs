using Godot;

// The settings of the looping letter animations: each has its own switch, so they combine.
// A Godot object, so the edit history can change its properties by name.
public partial class TextAnimation : RefCounted
{
	public const float MaxHeight = 200;
	public const float MaxAngle = 45;
	public const float MaxAmount = 1;
	public const float MaxSpeed = 10;
	public const float MaxDelay = 1;
	public const float MaxPause = 10;
	public const float MaxDistance = 50;
	public const float MaxJumps = 60;
	public const float MaxFollow = 60;

	public const float DefaultHopHeight = 20;
	public const float DefaultHopSpeed = 2;
	public const float DefaultHopDelay = 0.06f;
	public const float DefaultHopPause = 0.5f;
	public const float DefaultWiggleAngle = 12;
	public const float DefaultWiggleSpeed = 1.5f;
	public const float DefaultWiggleDelay = 0.08f;
	public const float DefaultBulgeAmount = 0.3f;
	public const float DefaultBulgeSpeed = 1.5f;
	public const float DefaultBulgeDelay = 0.08f;
	public const float DefaultShakeStrength = 3;
	public const float DefaultShakeSpeed = 20;
	public const float DefaultWobbleRadius = 6;
	public const float DefaultWobbleSpeed = 0.7f;
	public const float DefaultWobbleDelay = 0.15f;

	public bool Hop { get; set; }
	// In pixels.
	public float HopHeight { get; set; } = DefaultHopHeight;
	// Hops a second, for one letter.
	public float HopSpeed { get; set; } = DefaultHopSpeed;
	// Seconds from one letter's hop to the next one's.
	public float HopDelay { get; set; } = DefaultHopDelay;
	// Seconds of rest after the last letter has hopped.
	public float HopPause { get; set; } = DefaultHopPause;

	public bool Wiggle { get; set; }
	// In degrees, to either side.
	public float WiggleAngle { get; set; } = DefaultWiggleAngle;
	// Swings a second.
	public float WiggleSpeed { get; set; } = DefaultWiggleSpeed;
	public float WiggleDelay { get; set; } = DefaultWiggleDelay;

	public bool Bulge { get; set; }
	// 0.3 swells a letter to 130% and shrinks it to 70%.
	public float BulgeAmount { get; set; } = DefaultBulgeAmount;
	public float BulgeSpeed { get; set; } = DefaultBulgeSpeed;
	public float BulgeDelay { get; set; } = DefaultBulgeDelay;

	public bool Shake { get; set; }
	// The furthest a letter jumps from its place, in pixels.
	public float ShakeStrength { get; set; } = DefaultShakeStrength;
	// Jumps a second.
	public float ShakeSpeed { get; set; } = DefaultShakeSpeed;
	// How fast letters ease towards each new spot; higher is tighter. 0 jumps there.
	public float ShakeFollow { get; set; }

	public bool Wobble { get; set; }
	// In pixels.
	public float WobbleRadius { get; set; } = DefaultWobbleRadius;
	// Swings a second.
	public float WobbleSpeed { get; set; } = DefaultWobbleSpeed;
	// 0 moves the letters as one.
	public float WobbleDelay { get; set; } = DefaultWobbleDelay;
	// How fast letters ease towards the path; higher is tighter. 0 puts them on it.
	public float WobbleFollow { get; set; }

	// Draws the letters so they move smoothly, see SmoothFont. Some fonts can't be drawn
	// that way, so it can be switched off.
	public bool Smooth { get; set; } = true;

	// Whether any effect is on.
	public bool Any => Hop || Wiggle || Bulge || Shake || Wobble || ColourShift;

	private static string KeyStart(string prefix) => prefix == "" ? "" : $"{prefix}_";

	private static float Number(ConfigFile file, string section, string key, float fallback,
		float min, float max)
	{
		return Mathf.Clamp(file.GetValue(section, key, fallback).AsSingle(), min, max);
	}

	// Values missing from the file keep what is already here. A widget with several
	// gives each a prefix for its keys: "name" saves name_hop and so on.
	public void Load(ConfigFile file, string section, string prefix = "")
	{
		string start = KeyStart(prefix);
		Hop = file.GetValue(section, start + "hop", Hop).AsBool();
		HopHeight = Number(file, section, start + "hop_height", HopHeight, 0, MaxHeight);
		HopSpeed = Number(file, section, start + "hop_speed", HopSpeed, 0.1f, MaxSpeed);
		HopDelay = Number(file, section, start + "hop_delay", HopDelay, 0, MaxDelay);
		HopPause = Number(file, section, start + "hop_pause", HopPause, 0, MaxPause);

		Wiggle = file.GetValue(section, start + "wiggle", Wiggle).AsBool();
		WiggleAngle = Number(file, section, start + "wiggle_angle", WiggleAngle, 0, MaxAngle);
		WiggleSpeed = Number(file, section, start + "wiggle_speed", WiggleSpeed, 0.1f, MaxSpeed);
		WiggleDelay = Number(file, section, start + "wiggle_delay", WiggleDelay, 0, MaxDelay);

		Bulge = file.GetValue(section, start + "bulge", Bulge).AsBool();
		BulgeAmount = Number(file, section, start + "bulge_amount", BulgeAmount, 0, MaxAmount);
		BulgeSpeed = Number(file, section, start + "bulge_speed", BulgeSpeed, 0.1f, MaxSpeed);
		BulgeDelay = Number(file, section, start + "bulge_delay", BulgeDelay, 0, MaxDelay);

		Shake = file.GetValue(section, start + "shake", Shake).AsBool();
		ShakeStrength = Number(file, section, start + "shake_strength", ShakeStrength, 0, MaxDistance);
		ShakeSpeed = Number(file, section, start + "shake_speed", ShakeSpeed, 1, MaxJumps);
		ShakeFollow = Number(file, section, start + "shake_follow_speed", ShakeFollow, 0, MaxFollow);

		Wobble = file.GetValue(section, start + "wobble", Wobble).AsBool();
		WobbleRadius = Number(file, section, start + "wobble_radius", WobbleRadius, 0, MaxDistance);
		WobbleSpeed = Number(file, section, start + "wobble_speed", WobbleSpeed, 0.1f, MaxSpeed);
		WobbleDelay = Number(file, section, start + "wobble_delay", WobbleDelay, 0, MaxDelay);
		WobbleFollow = Number(file, section, start + "wobble_follow_speed", WobbleFollow, 0, MaxFollow);

		LoadColour(file, section, start);
		Smooth = file.GetValue(section, start + "smooth_letters", Smooth).AsBool();
	}

	public void Save(ConfigFile file, string section, string prefix = "")
	{
		string start = KeyStart(prefix);
		file.SetValue(section, start + "hop", Hop);
		file.SetValue(section, start + "hop_height", HopHeight);
		file.SetValue(section, start + "hop_speed", HopSpeed);
		file.SetValue(section, start + "hop_delay", HopDelay);
		file.SetValue(section, start + "hop_pause", HopPause);

		file.SetValue(section, start + "wiggle", Wiggle);
		file.SetValue(section, start + "wiggle_angle", WiggleAngle);
		file.SetValue(section, start + "wiggle_speed", WiggleSpeed);
		file.SetValue(section, start + "wiggle_delay", WiggleDelay);

		file.SetValue(section, start + "bulge", Bulge);
		file.SetValue(section, start + "bulge_amount", BulgeAmount);
		file.SetValue(section, start + "bulge_speed", BulgeSpeed);
		file.SetValue(section, start + "bulge_delay", BulgeDelay);

		file.SetValue(section, start + "shake", Shake);
		file.SetValue(section, start + "shake_strength", ShakeStrength);
		file.SetValue(section, start + "shake_speed", ShakeSpeed);
		file.SetValue(section, start + "shake_follow_speed", ShakeFollow);

		file.SetValue(section, start + "wobble", Wobble);
		file.SetValue(section, start + "wobble_radius", WobbleRadius);
		file.SetValue(section, start + "wobble_speed", WobbleSpeed);
		file.SetValue(section, start + "wobble_delay", WobbleDelay);
		file.SetValue(section, start + "wobble_follow_speed", WobbleFollow);

		SaveColour(file, section, start);
		file.SetValue(section, start + "smooth_letters", Smooth);
	}
}
