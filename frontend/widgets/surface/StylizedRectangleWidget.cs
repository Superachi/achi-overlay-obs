using System.Linq;
using Godot;

// A box that is a plain colour or an image, with corners, outline, gradient, tint, a mask
// image, tiling, scrolling and offset. All looks are in its RectangleStyle, drawn by a Surface.
// Spec: https://github.com/Superachi/achi-overlay-obs/issues/43
public partial class StylizedRectangleWidget : BoxWidget
{
	// Keys in the layout file: "surface_*", and "surface_texture_image" and "surface_mask_image",
	// which LayoutCleanup knows.
	private const string StylePrefix = "surface";

	private readonly RectangleStyle _style = new();
	private readonly NineSlicePlaceholder _placeholder = new();
	// Edit mode only: a mask file that can't be used otherwise just shows the whole box.
	private readonly Label _maskNote = new()
	{
		Text = "The mask image is missing or can't be read, so it cuts nothing.",
		AutowrapMode = TextServer.AutowrapMode.WordSmart,
		HorizontalAlignment = HorizontalAlignment.Center,
		MouseFilter = MouseFilterEnum.Ignore,
		Visible = false,
	};
	private Control _flipper;
	private Surface _surface;

	public const string TypeId = "stylized_rectangle";
	protected override string Type => TypeId;

	public StylizedRectangleWidget() : base(400, 200) { }

	// Thin enough for a line.
	public override float SmallestSide => 2;

	public override void _Ready()
	{
		// Flipping the surface's holder mirrors everything it draws, mask images included.
		// The placeholder's text stays out of it, and so does Content, which animates.
		_flipper = new Control { MouseFilter = MouseFilterEnum.Ignore };
		Content.AddChild(_flipper);
		_flipper.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
		_flipper.Resized += () => _flipper.PivotOffset = _flipper.Size / 2;

		_surface = new Surface(_style);
		_flipper.AddChild(_surface);
		_surface.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);

		Content.AddChild(_placeholder);
		Content.AddChild(_maskNote);
		_maskNote.SetAnchorsAndOffsetsPreset(LayoutPreset.TopWide);
		ApplyFlip();
	}

	public override void _Process(double delta)
	{
		_placeholder.Empty = _surface.PictureMissing;
		_maskNote.Visible = EditMode.Editing && _surface.MaskBroken;
	}

	public override ConfigTab[] ConfigTabs(WidgetActions actions)
	{
		return [
			.. RectangleRows.Tabs(this, actions, _style, extras: [.. actions.TransparencyProperties(this)
				.Select(row => row with
				{
					Label = "Widget transparency",
					Tooltip = "How see-through the whole widget is, image and colour alike. 0 is solid, 1 is invisible.",
				})]),
			new ConfigTab("Widget", [new ConfigGroup(null, Properties(actions))], "The widget itself"),
		];
	}

	public override void Load(ConfigFile file)
	{
		base.Load(file);
		_style.Load(file, Name, StylePrefix);
	}

	public override void Save(ConfigFile file)
	{
		base.Save(file);
		_style.Save(file, Name, StylePrefix);
	}

	// Mirrors the image, the mask, the gradient and the corners together.
	protected override void ApplyFlip()
	{
		if (_flipper is null)
			return;

		// The pivot is set here too: Resized may have fired before it was hooked up, which
		// would leave the pivot at the corner and mirror the box out of its bounds.
		_flipper.PivotOffset = _flipper.Size / 2;
		_flipper.Scale = new Vector2(FlipH ? -1 : 1, FlipV ? -1 : 1);
	}
}
