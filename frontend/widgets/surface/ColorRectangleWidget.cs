using Godot;

// A coloured rectangle for backgrounds, frames and bars: filled or outline, rounded
// corners, see-through, optionally a gradient. All looks are in its SurfaceStyle.
// Spec: https://github.com/Superachi/achi-overlay-obs/issues/12
public partial class ColorRectangleWidget : BoxWidget
{
	private readonly SurfaceStyle _style = new();
	private Surface _surface;

	public const string TypeId = "color_rectangle";
	protected override string Type => TypeId;

	public ColorRectangleWidget() : base(400, 200) { }

	// Thin enough for a line.
	public override float SmallestSide => 2;

	public override void _Ready()
	{
		_surface = new Surface(_style);
		Content.AddChild(_surface);
		_surface.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
		ApplyFlip();
	}

	public override ConfigTab[] ConfigTabs(WidgetActions actions)
	{
		return [
			new ConfigTab("Look", [new ConfigGroup(null, SurfaceRows.Create(this, actions, _style))],
				"Colour, corners, outline and gradient"),
			new ConfigTab("Widget", [new ConfigGroup(null, Properties(actions))], "The widget itself"),
		];
	}

	public override void Load(ConfigFile file)
	{
		base.Load(file);
		_style.Load(file, Name, "surface");
	}

	public override void Save(ConfigFile file)
	{
		base.Save(file);
		_style.Save(file, Name, "surface");
	}

	// Mirrors the gradient and the separate corners.
	protected override void ApplyFlip()
	{
		if (_surface is null)
			return;

		_surface.FlipH = FlipH;
		_surface.FlipV = FlipV;
	}
}
