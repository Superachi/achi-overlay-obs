using System;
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
	private FlipHolder _flipper;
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
		_flipper = new FlipHolder();
		Content.AddChild(_flipper);
		_flipper.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);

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
				})], textureExtras: SizeButtons(actions)),
			new ConfigTab("Widget", [new ConfigGroup(null, Properties(actions))], "The widget itself"),
		];
	}

	// Buttons that size the box after its picture.
	private WidgetProperty[] SizeButtons(WidgetActions actions)
	{
		// size gives the box wanted for a picture of the size given.
		ButtonProperty Button(string label, string tooltip, Func<Vector2, Vector2> size) =>
			new(label, () =>
			{
				Vector2 image = _style.Picture.ImageSize;
				if (image != Vector2.Zero)
					actions.Resize(this, FittingSize(size(image)));
			})
			{
				Tooltip = tooltip,
				Shown = () => _style.Picture.ImageSize != Vector2.Zero,
			};

		return [
			// The picture's proportions, so none of it is cut off.
			Button("Fit box to texture", "Resizes the box to show the whole image, at the size it is drawn now.",
				image => TextureLayout.WholePicture(Size, image, _style.Picture)),
			Button("Original size", "Resizes the box to the image's own size in pixels, as an image widget shows it.",
				image => image),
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
	protected override void ApplyFlip() => _flipper?.Mirror(FlipH, FlipV);
}
