using Godot;

// Turns the panel of a control into frosted glass. Its panel style gives the shape,
// and its colour and alpha the tint. Children are drawn on top, sharp.
// Only what Godot draws can be blurred, not what OBS adds.
public static class Frost
{
	private const string ShaderPath = "res://frontend/ui/effects/frosted.gdshader";

	// For a control that draws a StyleBoxFlat named "panel". It has to be in the
	// tree, as its style comes from the theme.
	public static void Apply(Control control)
	{
		var style = (StyleBoxFlat)control.GetThemeStylebox("panel").Duplicate();
		float tint = style.BgColor.A;
		// Drawn solid, so that its alpha only holds the shape and the fading.
		style.BgColor = new Color(style.BgColor, 1);
		control.AddThemeStyleboxOverride("panel", style);

		var material = new ShaderMaterial { Shader = GD.Load<Shader>(ShaderPath) };
		material.SetShaderParameter("tint", tint);
		control.Material = material;

		// Copies the screen anew just before the control is drawn, so that glass
		// over glass blurs both.
		control.AddChild(new BackBufferCopy
		{
			CopyMode = BackBufferCopy.CopyModeEnum.Viewport,
			ShowBehindParent = true,
		});
	}
}
