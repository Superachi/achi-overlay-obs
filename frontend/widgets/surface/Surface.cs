using Godot;

// A rectangle drawn as its SurfaceStyle says. Fills its parent, or set its size.
public partial class Surface : ColorRect
{
	private const string Shader = "res://frontend/widgets/surface/surface.gdshader";

	private readonly ShaderMaterial _material = new() { Shader = GD.Load<Shader>(Shader) };
	private SurfaceStyle _style;

	public Surface(SurfaceStyle style)
	{
		MouseFilter = MouseFilterEnum.Ignore;
		Material = _material;
		// Only a surface with a picture has anything to do every frame.
		SetProcess(false);
		Style = style;
		Resized += Apply;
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
		if (_picture != null)
			_picture.Changed += Apply;
		Apply();
	}

	public override void _ExitTree()
	{
		_style.Changed -= Apply;
		if (_picture != null)
			_picture.Changed -= Apply;
	}

	private void Apply()
	{
		SurfaceStyle style = _style;

		// A corner can't be rounder than half of the shortest side.
		float most = Mathf.Min(Size.X, Size.Y) / 2;
		Vector4 radii = style.Radii;
		radii = new Vector4(Mathf.Min(radii.X, most), Mathf.Min(radii.Y, most),
			Mathf.Min(radii.Z, most), Mathf.Min(radii.W, most));

		(Color start, Color end) = Colours(style);
		// A direction of 0 degrees is left to right, 90 top to bottom.
		float angle = Mathf.DegToRad(style.Direction);

		_material.SetShaderParameter("box_size", Size.Max(Vector2.One));
		_material.SetShaderParameter("radii", radii);
		_material.SetShaderParameter("outline_width",
			style.Outline ? Mathf.Min(style.OutlineWidth, most) : 0f);
		_material.SetShaderParameter("start_color", start);
		_material.SetShaderParameter("end_color", end);
		_material.SetShaderParameter("direction",
			style.Gradient ? new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) : Vector2.Zero);
		ApplyPicture();
	}
}
