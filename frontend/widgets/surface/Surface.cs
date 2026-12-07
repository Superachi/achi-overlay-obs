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
			if (IsInsideTree() && _rectangle == null)
				_style.Changed += Apply;
			Apply();
		}
	}

	// What the surface listens to while in the tree. A rectangle style tells of a change
	// in any of its parts, so that is all that is followed then, once per change.
	private void Follow(bool follow)
	{
		if (_rectangle != null)
		{
			_rectangle.Changed -= Apply;
			if (follow)
				_rectangle.Changed += Apply;
			return;
		}

		_style.Changed -= Apply;
		if (follow)
			_style.Changed += Apply;
		FollowPictures(follow);
	}

	// Only followed while in the tree: a style can outlive its surface, as a chat's does
	// the surfaces of its cards, and must then forget it.
	public override void _EnterTree()
	{
		Follow(true);
		Apply();
	}

	public override void _ExitTree()
	{
		Follow(false);
		// Out of the tree nothing is drawn, so the textures can go back to be shared or dropped.
		_pictureLayer?.Release();
		_maskLayer?.Release();
	}

	private void Apply()
	{
		SyncRectangle();
		SurfaceStyle style = _style;
		// With a picture, its tint and gradient mask are the colours, if the style has them.
		SurfaceStyle look = Picture != null && _tint != null ? _tint : style;

		// A corner can't be rounder than half of the shortest side.
		float most = Mathf.Min(Size.X, Size.Y) / 2;
		Vector4 radii = style.Radii;
		radii = new Vector4(Mathf.Min(radii.X, most), Mathf.Min(radii.Y, most),
			Mathf.Min(radii.Z, most), Mathf.Min(radii.W, most));

		// Before the colours, which depend on whether there is an image.
		// Textures are only held while in the tree: entering it applies again.
		if (IsInsideTree())
			ApplyPictures();

		(Color start, Color end) = Colours(look);
		// A direction of 0 degrees is left to right, 90 top to bottom.
		float angle = Mathf.DegToRad(look.Direction);

		_material.SetShaderParameter("box_size", Size.Max(Vector2.One));
		_material.SetShaderParameter("radii", radii);
		_material.SetShaderParameter("outline_width",
			style.Outline && Picture == null ? Mathf.Min(style.OutlineWidth, most) : 0f);
		_material.SetShaderParameter("start_color", start);
		_material.SetShaderParameter("end_color", end);
		_material.SetShaderParameter("direction",
			look.Gradient ? new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) : Vector2.Zero);
		SetProcess(HasImage(Picture) || HasImage(Mask));
	}
}
