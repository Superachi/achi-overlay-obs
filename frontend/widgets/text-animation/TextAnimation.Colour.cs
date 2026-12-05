using Godot;

// The settings of the colour shift.
public partial class TextAnimation
{
	// The values of ShiftMode.
	public const int Rainbow = 0;
	public const int Gradient = 1;

	public const float MaxShiftSpeed = 5;
	public const float MaxSpread = 0.5f;
	public const float DefaultShiftSpeed = 0.5f;
	public const float DefaultShiftSpread = 0.05f;
	public static readonly Color DefaultShiftFrom = new(1, 0.35f, 0.7f);
	public static readonly Color DefaultShiftTo = new(0.3f, 0.7f, 1);

	public bool ColourShift { get; set; }
	public bool ShiftLetters { get; set; } = true;
	public bool ShiftOutline { get; set; }
	public int ShiftMode { get; set; }
	// The two colours of a gradient.
	public Color ShiftFrom { get; set; } = DefaultShiftFrom;
	public Color ShiftTo { get; set; } = DefaultShiftTo;
	// Cycles a second.
	public float ShiftSpeed { get; set; } = DefaultShiftSpeed;
	// How much of a cycle lies between one letter and the next.
	public float ShiftSpread { get; set; } = DefaultShiftSpread;

	private void LoadColour(ConfigFile file, string section, string start)
	{
		ColourShift = file.GetValue(section, start + "colour_shift", ColourShift).AsBool();
		ShiftLetters = file.GetValue(section, start + "shift_letters", ShiftLetters).AsBool();
		ShiftOutline = file.GetValue(section, start + "shift_outline", ShiftOutline).AsBool();
		ShiftMode = Mathf.Clamp(file.GetValue(section, start + "shift_mode", ShiftMode).AsInt32(),
			Rainbow, Gradient);
		ShiftFrom = file.GetValue(section, start + "shift_from", ShiftFrom).AsColor();
		ShiftTo = file.GetValue(section, start + "shift_to", ShiftTo).AsColor();
		ShiftSpeed = Number(file, section, start + "shift_speed", ShiftSpeed, 0, MaxShiftSpeed);
		ShiftSpread = Number(file, section, start + "shift_spread", ShiftSpread, 0, MaxSpread);
	}

	private void SaveColour(ConfigFile file, string section, string start)
	{
		file.SetValue(section, start + "colour_shift", ColourShift);
		file.SetValue(section, start + "shift_letters", ShiftLetters);
		file.SetValue(section, start + "shift_outline", ShiftOutline);
		file.SetValue(section, start + "shift_mode", ShiftMode);
		file.SetValue(section, start + "shift_from", ShiftFrom);
		file.SetValue(section, start + "shift_to", ShiftTo);
		file.SetValue(section, start + "shift_speed", ShiftSpeed);
		file.SetValue(section, start + "shift_spread", ShiftSpread);
	}
}
