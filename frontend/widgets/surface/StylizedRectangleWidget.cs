using System;
using System.Linq;
using Godot;

// A box that is a plain colour or an image, with corners, outline, gradient, tint, a mask
// image, tiling, scrolling and offset. All looks are in its RectangleStyle, drawn by a Surface.
// Also the image widget: "Image" in Add widget is one set up for a picture.
// Specs: https://github.com/Superachi/achi-overlay-obs/issues/43 and /38
public partial class StylizedRectangleWidget : BoxWidget, IImageDropTarget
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
	// Set while the first picture of an empty box is waiting to be measured.
	private WidgetActions _fitting;

	public const string TypeId = "stylized_rectangle";
	protected override string Type => TypeId;

	// What Add widget asks for as "Image". It is saved as any stylized rectangle, and must
	// not be "image", which old layouts have for a widget that is gone.
	public const string ImagePresetId = "image_preset";
	// What the ids of such widgets start with.
	public const string ImageIdPrefix = "image";

	public StylizedRectangleWidget() : base(400, 200) { }

	// A new one for a picture: filled with a texture, stretched over the box.
	public static StylizedRectangleWidget ForImage()
	{
		var widget = new StylizedRectangleWidget();
		widget._style.Fill = RectangleStyle.TextureFill;
		widget._style.Picture.Fit = TextureStyle.Stretch;
		return widget;
	}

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

		// Once the new picture is measured, the box takes its size.
		if (_fitting is null || _surface.PictureFile != _style.Picture.FileName)
			return;

		WidgetActions actions = _fitting;
		_fitting = null;
		if (_style.Picture.ImageSize != Vector2.Zero)
			actions.ResizeWithLast(this, FittingSize(_style.Picture.ImageSize));
	}

	// For a new widget on the overlay, made for a dropped file: a stored picture of this
	// size, with the box to match.
	public void ShowPicture(string fileName, Vector2 size)
	{
		_style.Picture.FileName = fileName;
		Vector2 box = FittingSize(size);
		(Width, Height) = (box.X, box.Y);
	}

	// Only a box that is waiting for a picture: a file dropped on any other is a new widget.
	public bool TakeDroppedImage(string source, WidgetActions actions)
	{
		TextureStyle picture = _style.Picture;
		string extension = source.GetExtension().ToLowerInvariant();
		if (!_style.Textured || !picture.Enabled || picture.FileName != ""
			|| !ImageContent.Extensions.Contains(extension))
			return false;

		string fileName = ImageFileProperty.Copy(source);
		if (fileName is null)
			return false;

		TextureRows.SetFile(this, actions, picture, fileName);
		_fitting = actions;
		return true;
	}

	public override ConfigTab[] ConfigTabs(WidgetActions actions)
	{
		return [
			.. RectangleRows.Tabs(this, actions, _style, extras: [.. actions.TransparencyProperties(this)
				.Select(row => row with
				{
					Label = "Widget transparency",
					Tooltip = "How see-through the whole widget is, image and colour alike. 0 is solid, 1 is invisible.",
				})], textureExtras: SizeButtons(actions),
				// A picture for an empty box sets its size; swapping one keeps the box.
				textureChosen: previous =>
				{
					if (previous == "")
						_fitting = actions;
				}),
			new ConfigTab("Widget", [new ConfigGroup(null, Properties(actions))], "The widget itself"),
		];
	}

	// Buttons that size the box after its picture.
	private WidgetProperty[] SizeButtons(WidgetActions actions)
	{
		// size gives the box wanted for a picture of the size given. unchanged is told that
		// size, if the box has it already.
		ButtonProperty Button(string label, string tooltip, Func<Vector2, Vector2> size,
			Action<Vector2> unchanged = null) =>
			new(label, () =>
			{
				Vector2 image = _style.Picture.ImageSize;
				if (image == Vector2.Zero)
					return;

				Vector2 box = FittingSize(size(image));
				if (box == new Vector2(Width, Height))
					unchanged?.Invoke(image);
				else
					actions.Resize(this, box);
			})
			{
				Tooltip = tooltip,
				Shown = () => _style.Picture.Enabled && _style.Picture.ImageSize != Vector2.Zero,
			};

		return [
			// The picture's proportions, so none of it is cut off.
			Button("Fit box to texture", "Resizes the box to show the whole image, at the size it is drawn now.",
				image => TextureLayout.WholePicture(Size, image, _style.Picture)),
			Button("Original size", "Resizes the box to the image's own size in pixels.",
				image => image, TellAlreadyOriginal),
		];
	}

	// Pressing Original size then does nothing, which is puzzling if the picture looks
	// bigger or smaller than it is: that comes from the widget's scale.
	private void TellAlreadyOriginal(Vector2 image)
	{
		bool whole = new Vector2(Width, Height) == image.Round();
		string box = whole
			? $"The box is already the image's original size, {Width} x {Height} pixels."
			: "The image is larger than the screen allows, so the box is already as close to its original size as it can be.";
		string scale = Mathf.IsEqualApprox(Scale.X, 1)
			? "The widget's scale is 1, so it isn't enlarged or shrunk."
			: $"The widget itself is scaled, though: set Scale on the Widget tab back to 1 (it is {Scale.X:0.##} now).";
		GetTree().Root.AddChild(Modal.Notice("Already the original size", $"{box}\n\n{scale}"));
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
