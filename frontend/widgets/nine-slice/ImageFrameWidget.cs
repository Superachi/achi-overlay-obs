using Godot;

// A picture drawn as a 9-slice around a box of any size: a "window" graphic that fits.
// It can be animated (a PNG sprite sheet or a GIF) and scaled up.
public partial class ImageFrameWidget : BoxWidget, IImageDropTarget, IGuideDraggable
{
	// Keys in the layout file. The image is under "sprite", which LayoutCleanup knows.
	private const string StylePrefix = "frame";

	private NineSlice _slice;
	// Set while a newly chosen image is waiting to be measured.
	private WidgetActions _fitting;
	// Whether the Slicing tab is showing, which is when the guides are.
	private bool _slicingOpen;

	// Room around the box in edit mode, so the picture's edges can be seen.
	public override float SelectionPadding => 12;

	public const string TypeId = "image_frame";
	protected override string Type => TypeId;

	public ImageFrameWidget() : base(400, 300) { }

	public SpriteSheet Sprite { get; } = new("sprite");
	public NineSliceStyle Style { get; } = new();

	public override void _Ready()
	{
		_slice = new NineSlice(Sprite, Style);
		Content.AddChild(_slice);
		_slice.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
		ApplyFlip();
	}

	// Once the new image is measured, the box takes its size.
	public override void _Process(double delta)
	{
		// Lines at the borders, while selected and on the Slicing tab.
		_slice.ShowGuides = IsSelected && _slicingOpen;

		if (_fitting is null || _slice.BuiltFile != Sprite.FileName)
			return;

		WidgetActions actions = _fitting;
		_fitting = null;
		FitToImage(actions);
	}

	public override ConfigTab[] ConfigTabs(WidgetActions actions)
	{
		return [
			new ConfigTab("Image", NineSliceRows.Image(this, actions, Sprite, () => _fitting = actions),
				"The picture and how it plays"),
			new ConfigTab("Slicing", [new ConfigGroup(null, NineSliceRows.Slicing(this, actions, Style,
				() => new Vector2(Sprite.EffectiveCellWidth, Sprite.EffectiveCellHeight)))],
				"How the picture is cut into 9 and drawn", on => _slicingOpen = on),
			new ConfigTab("Widget", [new ConfigGroup(null, Properties(actions))], "The widget itself"),
		];
	}

	// The size of one picture, scaled down to fit the canvas as the image widget does,
	// and within what a box can be.
	private void FitToImage(WidgetActions actions)
	{
		Vector2 size = _slice.CellSize;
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
		Sprite.Load(file, Name);
		Style.Load(file, Name, StylePrefix);
	}

	public override void Save(ConfigFile file)
	{
		base.Save(file);
		Sprite.Save(file, Name);
		Style.Save(file, Name, StylePrefix);
	}

	public WidgetDrag GuideDragAt(Vector2 mouse) => _slice?.GuideDragAt(this, mouse);

	// Only while it has no image: a file dropped on a filled frame is a new image widget.
	public bool TakeDroppedImage(string source, WidgetActions actions)
	{
		string extension = source.GetExtension().ToLowerInvariant();
		if (Sprite.FileName != "" || extension is not ("png" or "gif"))
			return false;

		string fileName = ImageFileProperty.Copy(source);
		if (fileName is null)
			return false;

		NineSliceRows.SetImage(this, actions, Sprite, fileName);
		_fitting = actions;
		return true;
	}

	// Mirrors the picture within the box.
	protected override void ApplyFlip()
	{
		if (_slice is null)
			return;

		_slice.FlipH = FlipH;
		_slice.FlipV = FlipV;
	}
}
