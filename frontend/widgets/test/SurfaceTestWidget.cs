using Godot;

// A box drawn with a RectangleStyle, to try the style and its linked window out. Not a real
// widget: the ones that use rectangles (the stylized rectangle, clock, chat) copy what it does.
public partial class SurfaceTestWidget : BoxWidget
{
	private readonly RectangleStyle _style = new();

	public const string TypeId = "test_surface";
	protected override string Type => TypeId;

	public SurfaceTestWidget() : base(400, 200) { }

	public override void _Ready()
	{
		var surface = new Surface(_style);
		Content.AddChild(surface);
		surface.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
	}

	public override WidgetProperty[] Properties(WidgetActions actions)
	{
		return [
			.. base.Properties(actions),
			RectangleWindow.Create(this, actions, _style, "Rectangle",
				"Colour or texture, corners and mask, in a window of its own."),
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
}
