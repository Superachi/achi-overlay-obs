using Godot;

// A picture drawn as a 9-slice around a box of any size: a "window" graphic that fits.
// It can be animated (a PNG sprite sheet or a GIF) and scaled up.
public partial class ImageFrameWidget : BoxWidget, IImageDropTarget
{
	// Keys in the layout file. The image is under "sprite", which LayoutCleanup knows.
	private const string StylePrefix = "frame";

	private NineSlice _slice;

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

	public override WidgetProperty[] Properties(WidgetActions actions)
	{
		return [.. base.Properties(actions), .. NineSliceRows.Create(this, actions, Sprite, Style)];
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

	// Only while it has no image: a file dropped on a filled frame is a new image widget.
	public bool TakeDroppedImage(string source, WidgetActions actions)
	{
		string extension = source.GetExtension().ToLowerInvariant();
		if (Sprite.FileName != "" || extension is not ("png" or "gif"))
			return false;

		string fileName = ImageFileProperty.Copy(source);
		if (fileName is null)
			return false;

		actions.SetSetting(this, Sprite, SpriteSheet.PropertyName.FileName, fileName);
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
