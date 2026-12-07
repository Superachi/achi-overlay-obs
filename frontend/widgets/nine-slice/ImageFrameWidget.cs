using System.Linq;
using Godot;

// A picture drawn as a 9-slice around a box of any size: a "window" graphic that fits.
// It is a Surface filled with a TextureStyle that starts sliced, so it has all that the
// texture input offers.
public partial class ImageFrameWidget : BoxWidget, IImageDropTarget, IGuideDraggable
{
	// Keys in the layout file, as from before the texture input (issue #46): the image is
	// under "sprite", which LayoutCleanup knows, and the slicing under "frame".
	private const string TexturePrefix = "sprite";
	private const string SlicePrefix = "frame";

	private readonly NineSlicePlaceholder _placeholder = new();
	private FlipHolder _flipper;
	private Surface _surface;
	private NineSliceGuides _guides;
	// Set while a newly chosen image is waiting to be measured.
	private WidgetActions _fitting;
	// How many image settings windows are open, which is when the guides show.
	private int _settingsOpen;

	// Room around the box in edit mode, so the picture's edges can be seen.
	public override float SelectionPadding => 12;

	public const string TypeId = "image_frame";
	protected override string Type => TypeId;

	public ImageFrameWidget() : base(400, 300) { }

	public TextureStyle Image { get; } = new(sliced: true);

	public override void _Ready()
	{
		_flipper = new FlipHolder();
		Content.AddChild(_flipper);
		_flipper.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);

		_surface = new Surface(new SurfaceStyle()) { Picture = Image };
		_flipper.AddChild(_surface);
		_surface.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);

		// Outside the flipper: its text stays readable, and the guides mirror themselves.
		Content.AddChild(_placeholder);
		_guides = new NineSliceGuides(Image.Slice);
		Content.AddChild(_guides);
		_guides.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
		ApplyFlip();
	}

	public override void _Process(double delta)
	{
		_placeholder.Empty = _surface.PictureMissing;
		// Lines at the borders, while selected and the image's settings are open.
		_guides.Visible = IsSelected && _settingsOpen > 0 && Image.Sliced;
		_guides.Update(Image.Slice.Fitted(Image.ImageSize, _surface.Size), FlipH, FlipV,
			!_surface.PictureMissing, Image.ImageSize);

		// Once the new image is measured, the box takes its size.
		if (_fitting is null || _surface.PictureFile != Image.FileName)
			return;

		WidgetActions actions = _fitting;
		_fitting = null;
		FitToImage(actions);
	}

	public override ConfigTab[] ConfigTabs(WidgetActions actions)
	{
		return [
			new ConfigTab("Image", [new ConfigGroup(null, TextureWindow.Create(this, actions, Image, "Image",
					"The picture around the box (PNG, JPG, GIF, ICO or SVG).",
					showing: on => _settingsOpen += on ? 1 : -1, fileChosen: () => _fitting = actions))],
				"The picture and how it is drawn"),
			new ConfigTab("Widget", [new ConfigGroup(null, Properties(actions))], "The widget itself"),
		];
	}

	// The size of one picture, scaled down to fit the canvas as the image widget does,
	// and within what a box can be.
	private void FitToImage(WidgetActions actions)
	{
		Vector2 size = Image.ImageSize;
		if (size == Vector2.Zero)
			return;

		Vector2 canvas = GetViewport().GetVisibleRect().Size;
		float fit = Mathf.Min(1, Mathf.Min(canvas.X / (size.X * Scale.X), canvas.Y / (size.Y * Scale.Y)));
		size = (size * fit).Round();
		actions.ResizeWithLast(this, new Vector2(
			Mathf.Clamp(size.X, MinSide, MaxWidth), Mathf.Clamp(size.Y, MinSide, MaxHeight)));
	}

	public override void Load(ConfigFile file)
	{
		base.Load(file);
		Image.Load(file, Name, TexturePrefix, TexturePrefix, SlicePrefix);
	}

	public override void Save(ConfigFile file)
	{
		base.Save(file);
		Image.Save(file, Name, TexturePrefix, TexturePrefix, SlicePrefix);
	}

	public WidgetDrag GuideDragAt(Vector2 mouse) => _guides?.DragAt(this, mouse);

	// Only while it has no image: a file dropped on a filled frame is a new image widget.
	public bool TakeDroppedImage(string source, WidgetActions actions)
	{
		string extension = source.GetExtension().ToLowerInvariant();
		if (Image.FileName != "" || !ImageContent.Extensions.Contains(extension))
			return false;

		string fileName = ImageFileProperty.Copy(source);
		if (fileName is null)
			return false;

		TextureRows.SetFile(this, actions, Image, fileName);
		_fitting = actions;
		return true;
	}

	// Mirrors the picture within the box.
	protected override void ApplyFlip() => _flipper?.Mirror(FlipH, FlipV);
}
