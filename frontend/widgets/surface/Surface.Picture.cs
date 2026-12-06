using Godot;

// The images of a Surface (issue #13). A Picture fills the box with an image instead of a
// colour, which the style's colours then mask and tint. A Mask cuts the box, whatever
// fills it, into the shape of another image. Both can tile and scroll, each on its own.
public partial class Surface
{
	private PictureLayer _pictureLayer;
	private PictureLayer _maskLayer;

	// Null for a plain colour.
	public TextureStyle Picture
	{
		get => _pictureLayer?.Style;
		set => SetLayer(_pictureLayer ??= new PictureLayer(_material, "picture"), value);
	}

	// Null for no cut-out.
	public TextureStyle Mask
	{
		get => _maskLayer?.Style;
		set => SetLayer(_maskLayer ??= new PictureLayer(_material, "mask"), value);
	}

	// True while a picture is set and its file has no usable image.
	public bool PictureMissing => _pictureLayer?.Missing ?? false;

	// True while the mask names a file that is missing or can't be read: it then cuts nothing.
	public bool MaskBroken => _maskLayer?.Broken ?? false;

	public override void _Process(double delta)
	{
		Vector2 box = Size.Max(Vector2.One);
		PictureChange picture = _pictureLayer?.Advance(delta, box) ?? PictureChange.None;
		PictureChange mask = _maskLayer?.Advance(delta, box) ?? PictureChange.None;
		if (picture == PictureChange.Reload || mask == PictureChange.Reload)
		{
			ApplyPictures();
			return;
		}

		// Scrolling only moves the origin, so the rest isn't given again every frame.
		if (picture == PictureChange.Scroll)
			_pictureLayer.Move(box);
		if (mask == PictureChange.Scroll)
			_maskLayer.Move(box);
	}

	// With a picture, the colours multiply into it: white unless tinted, and only
	// see-through where the gradient mask is on.
	private (Color Start, Color End) Colours(SurfaceStyle style)
	{
		TextureStyle picture = Picture;
		if (picture == null)
			return (new Color(style.Color, 1 - style.StartTransparency),
				new Color(style.EndColor, 1 - style.EndTransparency));

		// Nothing to show yet: the widget's drop zone is there instead.
		if (PictureMissing)
			return (Colors.Transparent, Colors.Transparent);

		Color start = picture.Tint ? style.Color : Colors.White;
		Color end = picture.Tint && style.Gradient ? style.EndColor : start;
		return (new Color(start, style.Gradient ? 1 - style.StartTransparency : 1),
			new Color(end, style.Gradient ? 1 - style.EndTransparency : 1));
	}

	private void ApplyPictures()
	{
		Vector2 box = Size.Max(Vector2.One);
		_pictureLayer?.Apply(box);
		_maskLayer?.Apply(box);
	}

	private void SetLayer(PictureLayer layer, TextureStyle style)
	{
		if (layer.Style != null)
			layer.Style.Changed -= Apply;

		layer.Style = style;
		if (IsInsideTree() && style != null && _rectangle == null)
			style.Changed += Apply;
		Apply();
	}

	// Only an image has anything to do every frame: it may scroll, or have to be loaded.
	private static bool HasImage(TextureStyle style) => style is { FileName: not "" };

	// Only followed while in the tree, as the surface's own style is.
	private void FollowPictures(bool follow)
	{
		foreach (TextureStyle style in new[] { Picture, Mask })
		{
			if (style == null)
				continue;

			style.Changed -= Apply;
			if (follow)
				style.Changed += Apply;
		}
	}
}
