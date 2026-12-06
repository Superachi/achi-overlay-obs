using Godot;

// A rectangle filled with an image: rounded corners, tiling, scrolling, see-through, and
// a gradient mask and tint over it. Looks live in the surface (see Surface.Picture).
// Spec: https://github.com/Superachi/achi-overlay-obs/issues/13
public partial class TextureRectangleWidget : BoxWidget
{
	// Keys in the layout file: "texture_image", which LayoutCleanup knows, and "surface_*".
	private const string TexturePrefix = "texture";
	private const string SurfacePrefix = "surface";
	// "mask_image", also known to LayoutCleanup.
	private const string MaskPrefix = "mask";

	private readonly SurfaceStyle _style = NewStyle();
	private readonly TextureStyle _texture = new();
	private readonly TextureStyle _mask = new();
	private readonly NineSlicePlaceholder _placeholder = new();
	// Edit mode only: a mask file that can't be used otherwise just shows the whole texture.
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

	public const string TypeId = "texture_rectangle";
	protected override string Type => TypeId;

	public TextureRectangleWidget() : base(400, 300) { }

	// White, so the tint starts as no tint, and what reset gives.
	private static SurfaceStyle NewStyle() => new() { Color = Colors.White, EndColor = Colors.White };

	public override void _Ready()
	{
		// Flipping the surface's holder mirrors everything it draws, mask images included.
		// The placeholder's text stays out of it, and so does Content, which animates.
		_flipper = new Control { MouseFilter = MouseFilterEnum.Ignore };
		Content.AddChild(_flipper);
		_flipper.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
		_flipper.Resized += () => _flipper.PivotOffset = _flipper.Size / 2;

		_surface = new Surface(_style) { Picture = _texture, Mask = _mask };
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
			new ConfigTab("Texture", [new ConfigGroup(null, TextureRows.Image(this, actions, _texture))],
				"The image and how it fills the box"),
			new ConfigTab("Mask image", [new ConfigGroup(null, TextureRows.Image(this, actions, _mask, mask: true))],
				"An image that cuts the box into its shape"),
			new ConfigTab("Look", [
				new ConfigGroup(null, actions.TransparencyProperties(this)),
				new ConfigGroup("Gradient mask and tint",
					TextureRows.Gradient(this, actions, _texture, _style, NewStyle())),
				new ConfigGroup("Corners", SurfaceRows.Create(this, actions, _style, defaults: NewStyle(),
					cornersOnly: true)),
			], "Fading, colouring and rounding the texture"),
			new ConfigTab("Widget", [new ConfigGroup(null, Properties(actions))], "The widget itself"),
		];
	}

	public override void Load(ConfigFile file)
	{
		base.Load(file);
		_style.Load(file, Name, SurfacePrefix);
		_texture.Load(file, Name, TexturePrefix);
		_mask.Load(file, Name, MaskPrefix);
	}

	public override void Save(ConfigFile file)
	{
		base.Save(file);
		_style.Save(file, Name, SurfacePrefix);
		_texture.Save(file, Name, TexturePrefix);
		_mask.Save(file, Name, MaskPrefix);
	}

	// Mirrors the texture, the masks and the corners together.
	protected override void ApplyFlip()
	{
		if (_flipper is null)
			return;

		_flipper.Scale = new Vector2(FlipH ? -1 : 1, FlipV ? -1 : 1);
	}
}
