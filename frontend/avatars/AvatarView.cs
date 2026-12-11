using Godot;

// One avatar as a rounded picture, in the size and roundness of an AvatarStyle, which it
// follows as it changes. Hidden while the style says not to show avatars.
public partial class AvatarView : TextureRect
{
	private const string ShaderPath = "res://frontend/avatars/avatar.gdshader";

	private readonly AvatarStyle _style;
	private readonly ShaderMaterial _material = new() { Shader = GD.Load<Shader>(ShaderPath) };
	private (int Size, float Roundness) _shown;

	// Godot needs a constructor without parameters.
	public AvatarView() { }

	public AvatarView(AvatarStyle style, Texture2D picture)
	{
		_style = style;
		Texture = picture;
		ExpandMode = ExpandModeEnum.IgnoreSize;
		StretchMode = StretchModeEnum.Scale;
		// Shown smaller than it is.
		TextureFilter = TextureFilterEnum.LinearWithMipmaps;
		MouseFilter = MouseFilterEnum.Ignore;
		Material = _material;
		Apply();
	}

	public override void _Process(double delta)
	{
		Apply();
	}

	private void Apply()
	{
		Visible = _style.Show;
		(int, float) wanted = (_style.Size, _style.Roundness);
		if (_shown == wanted && _shown != default)
			return;

		_shown = (_style.Size, _style.Roundness);
		CustomMinimumSize = new Vector2(_style.Size, _style.Size);
		_material.SetShaderParameter("box_size", new Vector2(_style.Size, _style.Size));
		_material.SetShaderParameter("roundness", _style.Roundness);
	}
}
