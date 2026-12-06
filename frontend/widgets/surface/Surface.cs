using Godot;

// A rectangle drawn as its SurfaceStyle says. Fills its parent, or set its size.
public partial class Surface : ColorRect
{
	private const string Shader = "res://frontend/widgets/surface/surface.gdshader";

	private readonly ShaderMaterial _material = new() { Shader = GD.Load<Shader>(Shader) };
	private SurfaceStyle _style;
	private bool _flipH;
	private bool _flipV;

	public Surface(SurfaceStyle style)
	{
		MouseFilter = MouseFilterEnum.Ignore;
		Material = _material;
		Style = style;
		Resized += Apply;
	}

	// Mirror the corners and the gradient across the box.
	public bool FlipH
	{
		get => _flipH;
		set { _flipH = value; Apply(); }
	}

	public bool FlipV
	{
		get => _flipV;
		set { _flipV = value; Apply(); }
	}

	public SurfaceStyle Style
	{
		get => _style;
		set
		{
			if (_style != null)
				_style.Changed -= Apply;

			_style = value;
			if (IsInsideTree())
				_style.Changed += Apply;
			Apply();
		}
	}

	// Only followed while in the tree: a style can outlive its surface, as a chat's does
	// the surfaces of its cards, and must then forget it.
	public override void _EnterTree()
	{
		_style.Changed += Apply;
		Apply();
	}

	public override void _ExitTree()
	{
		_style.Changed -= Apply;
	}

	private void Apply()
	{
		SurfaceStyle style = _style;

		// A corner can't be rounder than half of the shortest side.
		float most = Mathf.Min(Size.X, Size.Y) / 2;
		Vector4 radii = style.Radii;
		radii = new Vector4(Mathf.Min(radii.X, most), Mathf.Min(radii.Y, most),
			Mathf.Min(radii.Z, most), Mathf.Min(radii.W, most));

		// Order: top left, top right, bottom right, bottom left.
		if (_flipH)
			radii = new Vector4(radii.Y, radii.X, radii.W, radii.Z);
		if (_flipV)
			radii = new Vector4(radii.W, radii.Z, radii.Y, radii.X);

		var start = new Color(style.Color, 1 - style.StartTransparency);
		var end = new Color(style.EndColor, 1 - style.EndTransparency);
		// A direction of 0 degrees is left to right, 90 top to bottom.
		float angle = Mathf.DegToRad(style.Direction);
		var run = new Vector2(Mathf.Cos(angle) * (_flipH ? -1 : 1), Mathf.Sin(angle) * (_flipV ? -1 : 1));

		_material.SetShaderParameter("box_size", Size.Max(Vector2.One));
		_material.SetShaderParameter("radii", radii);
		_material.SetShaderParameter("outline_width",
			style.Outline ? Mathf.Min(style.OutlineWidth, most) : 0f);
		_material.SetShaderParameter("start_color", start);
		_material.SetShaderParameter("end_color", end);
		_material.SetShaderParameter("direction",
			style.Gradient ? run : Vector2.Zero);
	}
}
