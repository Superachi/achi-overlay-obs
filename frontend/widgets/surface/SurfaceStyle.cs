using System;
using Godot;

// How a rectangle looks: filled or outline, rounded corners, see-through, gradient.
// A Godot object, so the edit history can change its properties by name. Hold one in
// a widget and give it to a Surface. Saved in the widget's section, as ChatOutline.
public partial class SurfaceStyle : RefCounted
{
	public const float MaxOutlineWidth = 100;
	public const float MaxRadius = 540;
	public static readonly Color DefaultColor = Color.FromHtml("#3A7BD5");

	private bool _outline;
	private float _outlineWidth = 4;
	private float _radius;
	private bool _separateCorners;
	private float _topLeft;
	private float _topRight;
	private float _bottomRight;
	private float _bottomLeft;
	private Color _color = DefaultColor;
	private bool _gradient;
	private Color _endColor = Colors.Black;
	private float _startTransparency;
	private float _endTransparency;
	private float _direction = 90;

	// Told after any value changed, by the user, by undo or by loading.
	public event Action Changed;

	// Outline draws only a border, which grows inward.
	public bool Outline { get => _outline; set => Set(ref _outline, value); }
	public float OutlineWidth { get => _outlineWidth; set => Set(ref _outlineWidth, Mathf.Clamp(value, 1, MaxOutlineWidth)); }

	// One radius for all corners, or one each while SeparateCorners is on.
	public float Radius { get => _radius; set => Set(ref _radius, Clamp(value)); }
	public bool SeparateCorners { get => _separateCorners; set => Set(ref _separateCorners, value); }
	public float TopLeft { get => _topLeft; set => Set(ref _topLeft, Clamp(value)); }
	public float TopRight { get => _topRight; set => Set(ref _topRight, Clamp(value)); }
	public float BottomRight { get => _bottomRight; set => Set(ref _bottomRight, Clamp(value)); }
	public float BottomLeft { get => _bottomLeft; set => Set(ref _bottomLeft, Clamp(value)); }

	// The colour has no alpha: see-through is a number of its own, 0 solid, 1 invisible.
	public Color Color { get => _color; set => Set(ref _color, new Color(value, 1)); }
	public float StartTransparency { get => _startTransparency; set => Set(ref _startTransparency, Mathf.Clamp(value, 0, 1)); }

	public bool Gradient { get => _gradient; set => Set(ref _gradient, value); }
	public Color EndColor { get => _endColor; set => Set(ref _endColor, new Color(value, 1)); }
	public float EndTransparency { get => _endTransparency; set => Set(ref _endTransparency, Mathf.Clamp(value, 0, 1)); }
	// In degrees: 0 runs left to right, 90 top to bottom.
	public float Direction { get => _direction; set => Set(ref _direction, Mathf.PosMod(value, 360)); }

	// The radii to draw, in the order top left, top right, bottom right, bottom left.
	public Vector4 Radii => _separateCorners
		? new Vector4(_topLeft, _topRight, _bottomRight, _bottomLeft)
		: new Vector4(_radius, _radius, _radius, _radius);

	// Values missing from the file keep what is already here.
	public void Load(ConfigFile file, string section, string prefix)
	{
		Outline = file.GetValue(section, $"{prefix}_outline", Outline).AsBool();
		OutlineWidth = file.GetValue(section, $"{prefix}_outline_width", OutlineWidth).AsSingle();
		Radius = file.GetValue(section, $"{prefix}_radius", Radius).AsSingle();
		SeparateCorners = file.GetValue(section, $"{prefix}_separate_corners", SeparateCorners).AsBool();
		TopLeft = file.GetValue(section, $"{prefix}_radius_top_left", TopLeft).AsSingle();
		TopRight = file.GetValue(section, $"{prefix}_radius_top_right", TopRight).AsSingle();
		BottomRight = file.GetValue(section, $"{prefix}_radius_bottom_right", BottomRight).AsSingle();
		BottomLeft = file.GetValue(section, $"{prefix}_radius_bottom_left", BottomLeft).AsSingle();
		Color = file.GetValue(section, $"{prefix}_color", Color).AsColor();
		StartTransparency = file.GetValue(section, $"{prefix}_transparency", StartTransparency).AsSingle();
		Gradient = file.GetValue(section, $"{prefix}_gradient", Gradient).AsBool();
		EndColor = file.GetValue(section, $"{prefix}_end_color", EndColor).AsColor();
		EndTransparency = file.GetValue(section, $"{prefix}_end_transparency", EndTransparency).AsSingle();
		Direction = file.GetValue(section, $"{prefix}_direction", Direction).AsSingle();
	}

	public void Save(ConfigFile file, string section, string prefix)
	{
		file.SetValue(section, $"{prefix}_outline", Outline);
		file.SetValue(section, $"{prefix}_outline_width", OutlineWidth);
		file.SetValue(section, $"{prefix}_radius", Radius);
		file.SetValue(section, $"{prefix}_separate_corners", SeparateCorners);
		file.SetValue(section, $"{prefix}_radius_top_left", TopLeft);
		file.SetValue(section, $"{prefix}_radius_top_right", TopRight);
		file.SetValue(section, $"{prefix}_radius_bottom_right", BottomRight);
		file.SetValue(section, $"{prefix}_radius_bottom_left", BottomLeft);
		file.SetValue(section, $"{prefix}_color", Color);
		file.SetValue(section, $"{prefix}_transparency", StartTransparency);
		file.SetValue(section, $"{prefix}_gradient", Gradient);
		file.SetValue(section, $"{prefix}_end_color", EndColor);
		file.SetValue(section, $"{prefix}_end_transparency", EndTransparency);
		file.SetValue(section, $"{prefix}_direction", Direction);
	}

	private static float Clamp(float radius) => Mathf.Clamp(radius, 0, MaxRadius);

	private void Set<T>(ref T field, T value)
	{
		if (Equals(field, value))
			return;

		field = value;
		Changed?.Invoke();
	}
}
