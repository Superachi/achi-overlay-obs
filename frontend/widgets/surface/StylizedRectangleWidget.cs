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

	public const string TypeId = "stylized_rectangle";
	protected override string Type => TypeId;

	// What Add widget asks for as "Image". It is saved as any stylized rectangle, and must
	// not be "image", which old layouts have for a widget that is gone.
	public const string ImagePresetId = "image_preset";
	// What the ids of such widgets start with.
	public const string ImageIdPrefix = "image";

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
		// Drops go through a locked widget, unless it is selected.
		_placeholder.TakesDrops = !IsLocked || IsSelected;
		_maskNote.Visible = EditMode.Editing && _surface.MaskBroken;
	}

	// A new one for a picture: filled with a texture, stretched over the box.
	public static StylizedRectangleWidget ForImage()
	{
		var widget = new StylizedRectangleWidget();
		widget._style.Fill = RectangleStyle.TextureFill;
		widget._style.Picture.Fit = TextureStyle.Stretch;
		return widget;
	}

	// For a new widget on the overlay, made for a dropped file: a stored picture of this
	// size, with the box to match.
	public void ShowPicture(string fileName, Vector2 size)
	{
		_style.Picture.FileName = fileName;
		Vector2 box = FittingSize(size);
		(Width, Height) = (box.X, box.Y);
	}

	// Only a box that is waiting for a picture, having none or one that can't be read: a file
	// dropped on any other is a new widget.
	public bool TakeDroppedImage(string source, WidgetActions actions)
	{
		TextureStyle picture = _style.Picture;
		string extension = source.GetExtension().ToLowerInvariant();
		if (!_style.Textured || !_surface.PictureMissing
			|| !ImageContent.Extensions.Contains(extension))
			return false;

		string fileName = ImageFileProperty.Copy(source);
		if (fileName is null)
			return false;

		// The lost file itself, dropped again: nothing changes but that it can be read.
		if (fileName == picture.FileName)
			_surface.ReloadPicture();
		else
			TextureRows.SetFile(this, actions, picture, fileName, BoxFor(fileName));
		return true;
	}

	// Asked before a stored picture is set: one for an empty box sets its size, while
	// swapping pictures keeps the box.
	private Vector2? BoxFor(string fileName)
	{
		if (_style.Picture.FileName != "")
			return null;

		Vector2 size = ImageContent.SizeOf(ImageContent.Folder + fileName);
		return size == Vector2.Zero ? null : FittingSize(_style.Picture.Turned(size));
	}

	public override ConfigTab[] ConfigTabs(WidgetActions actions)
	{
		return [
			.. RectangleRows.Tabs(this, actions, _style, extras: [.. actions.TransparencyProperties(this)
				.Select(row => row with
				{
					Label = "Widget transparency",
					Tooltip = "How see-through the whole widget is, image and colour alike. 0 is solid, 1 is invisible.",
				})], textureExtras: SizeButtons(actions), textureBox: BoxFor),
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
