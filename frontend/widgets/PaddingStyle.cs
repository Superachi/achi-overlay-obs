using Godot;

// Room between a box's edges and what is in it: one number for all sides, or one each
// while Separate is on. A Godot object, so the edit history can change it by name.
public partial class PaddingStyle : RefCounted
{
	public const float Most = 200;

	private float _all;
	private float _left;
	private float _top;
	private float _right;
	private float _bottom;

	public float All { get => _all; set => _all = Clamp(value); }
	public bool Separate { get; set; }
	public float Left { get => _left; set => _left = Clamp(value); }
	public float Top { get => _top; set => _top = Clamp(value); }
	public float Right { get => _right; set => _right = Clamp(value); }
	public float Bottom { get => _bottom; set => _bottom = Clamp(value); }

	// The padding in use, in the order left, top, right, bottom.
	public Vector4 Sides => Separate
		? new Vector4(_left, _top, _right, _bottom)
		: new Vector4(_all, _all, _all, _all);

	// Values missing from the file keep what is already here.
	public void Load(ConfigFile file, string section, string prefix)
	{
		All = file.GetValue(section, $"{prefix}_padding", All).AsSingle();
		Separate = file.GetValue(section, $"{prefix}_separate_padding", Separate).AsBool();
		Left = file.GetValue(section, $"{prefix}_padding_left", Left).AsSingle();
		Top = file.GetValue(section, $"{prefix}_padding_top", Top).AsSingle();
		Right = file.GetValue(section, $"{prefix}_padding_right", Right).AsSingle();
		Bottom = file.GetValue(section, $"{prefix}_padding_bottom", Bottom).AsSingle();
	}

	public void Save(ConfigFile file, string section, string prefix)
	{
		file.SetValue(section, $"{prefix}_padding", All);
		file.SetValue(section, $"{prefix}_separate_padding", Separate);
		file.SetValue(section, $"{prefix}_padding_left", Left);
		file.SetValue(section, $"{prefix}_padding_top", Top);
		file.SetValue(section, $"{prefix}_padding_right", Right);
		file.SetValue(section, $"{prefix}_padding_bottom", Bottom);
	}

	private static float Clamp(float padding) => Mathf.Clamp(padding, 0, Most);
}
