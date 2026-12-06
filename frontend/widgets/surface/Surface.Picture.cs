using Godot;

// The picture of a Surface (issue #13): given a TextureStyle, the box is filled with an
// image, which can tile and scroll. The style's colours then mask and tint it.
public partial class Surface
{
	private TextureStyle _picture;
	private Texture2D _texture;
	private Vector2 _textureSize;
	// The file the texture was loaded for. Also set when it failed, so it isn't tried every frame.
	private string _loadedFile = "";
	// How far the picture has scrolled, in box pixels, wrapped to one period.
	private Vector2 _scroll;
	private bool _flipPictureH;
	private bool _flipPictureV;

	// Null for a plain surface.
	public TextureStyle Picture
	{
		get => _picture;
		set
		{
			if (_picture != null)
				_picture.Changed -= Apply;

			_picture = value;
			if (IsInsideTree() && _picture != null)
				_picture.Changed += Apply;
			SetProcess(_picture != null);
			Apply();
		}
	}

	// Mirrors the picture in the box, not the mask and tint.
	public bool FlipPictureH
	{
		get => _flipPictureH;
		set { _flipPictureH = value; ApplyPicture(); }
	}

	public bool FlipPictureV
	{
		get => _flipPictureV;
		set { _flipPictureV = value; ApplyPicture(); }
	}

	// True while a picture is set and its file has no usable image.
	public bool PictureMissing => _picture != null && _texture == null;

	public override void _Process(double delta)
	{
		if (_picture == null)
			return;

		if (_loadedFile != _picture.FileName)
		{
			Apply();
			return;
		}

		if (_texture == null || _picture.ScrollSpeed <= 0)
			return;

		float angle = Mathf.DegToRad(_picture.ScrollDirection);
		Vector2 step = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * _picture.ScrollSpeed * (float)delta;
		Vector2 box = Size.Max(Vector2.One);
		(_, Vector2 extent) = TextureLayout.Place(box, _textureSize, _picture, Vector2.Zero);
		Vector2 period = TextureLayout.Period(box, extent, _picture);

		// Wrapped, so the number stays small however long it runs.
		_scroll = new Vector2(Mathf.PosMod(_scroll.X + step.X, period.X), Mathf.PosMod(_scroll.Y + step.Y, period.Y));
		ApplyPicture();
	}

	// With a picture, the colours multiply into it: white unless tinted, and only
	// see-through where the mask is on.
	private (Color Start, Color End) Colours(SurfaceStyle style)
	{
		if (_picture == null)
			return (new Color(style.Color, 1 - style.StartTransparency),
				new Color(style.EndColor, 1 - style.EndTransparency));

		Color start = _picture.Tint ? style.Color : Colors.White;
		Color end = _picture.Tint && style.Gradient ? style.EndColor : start;
		return (new Color(start, style.Gradient ? 1 - style.StartTransparency : 1),
			new Color(end, style.Gradient ? 1 - style.EndTransparency : 1));
	}

	private void ApplyPicture()
	{
		if (_picture == null)
		{
			_material.SetShaderParameter("textured", false);
			return;
		}

		if (_loadedFile != _picture.FileName)
		{
			_loadedFile = _picture.FileName;
			_texture = TextureSource.Load(_loadedFile, out _textureSize);
			_scroll = Vector2.Zero;
		}

		TextureFilter = _picture.Pixelated ? TextureFilterEnum.Nearest : TextureFilterEnum.LinearWithMipmaps;
		_material.SetShaderParameter("textured", _texture != null);
		if (_texture == null)
			return;

		(Vector2 origin, Vector2 extent) = TextureLayout.Place(Size.Max(Vector2.One), _textureSize, _picture, _scroll);
		_material.SetShaderParameter("picture", _texture);
		_material.SetShaderParameter("picture_origin", origin);
		_material.SetShaderParameter("picture_extent", extent);
		_material.SetShaderParameter("flip", new Vector2(_flipPictureH ? 1 : 0, _flipPictureV ? 1 : 0));
		_material.SetShaderParameter("tile",new Vector2(_picture.TileHorizontally ? 1 : 0, _picture.TileVertically ? 1 : 0));
	}
}
