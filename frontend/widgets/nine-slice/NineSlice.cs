using Godot;

// A picture drawn as a 9-slice that fills this control: the corners keep their shape,
// the edges and middle stretch or tile. The picture is a still image, a PNG sprite
// sheet or a GIF, as the SpriteSheet says; the NineSliceStyle says how it is cut.
// Add it to a widget's Content, full rect, and keep both objects as settings.
public partial class NineSlice : Control
{
	private readonly SpriteSheet _sheet;
	private readonly NineSliceStyle _style;
	private readonly SpriteSheetFrames _builder = new();
	private readonly NinePatchRect _patch = new() { MouseFilter = MouseFilterEnum.Ignore };
	private readonly Control _placeholder = new() { MouseFilter = MouseFilterEnum.Ignore };

	private static readonly Color GuideColor = new(1, 0.3f, 0.85f);

	private SpriteFrames _frames;
	// The size of one picture of the sheet, in pixels.
	private Vector2 _cell;
	// What the frames were last built for.
	private string _built;
	private int _index;
	private double _time;
	private readonly Control _guides = new() { MouseFilter = MouseFilterEnum.Ignore, Visible = false };
	// The borders as drawn, in pixels of the image: left, top, right, bottom.
	private Vector4 _borders;
	private bool _flipH;
	private bool _flipV;

	public NineSlice(SpriteSheet sheet, NineSliceStyle style)
	{
		_sheet = sheet;
		_style = style;
		MouseFilter = MouseFilterEnum.Ignore;
		BuildPlaceholder();
		Resized += Apply;
		_guides.Draw += DrawGuides;
	}

	// Draws lines where the borders cut the picture, to help setting them. For edit mode.
	public bool ShowGuides
	{
		get => _guides.Visible;
		set => _guides.Visible = value;
	}

	// Mirrors the picture within the box.
	public bool FlipH
	{
		get => _flipH;
		set { _flipH = value; Apply(); }
	}

	public bool FlipV
	{
		get => _flipV;
		set { _flipV = value; Apply(); }
	}

	// The file the frames were last built for, which may have failed to load.
	public string BuiltFile { get; private set; } = "";

	// The size of one picture in pixels, zero while there is none.
	public Vector2 CellSize => _frames is null ? Vector2.Zero : _cell;

	public override void _Ready()
	{
		AddChild(_patch);
		AddChild(_placeholder);
		AddChild(_guides);
		_guides.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
		Rebuild();
	}

	// Follows the file, the settings and undo, and plays the frames.
	public override void _Process(double delta)
	{
		if (_built != BuildKey())
			Rebuild();

		Apply();
		Play(delta);
	}

	// What needs new frames: the file and the cutting. The rest is applied as it is.
	private string BuildKey()
	{
		return $"{_sheet.FileName}|{_sheet.CellWidth}|{_sheet.CellHeight}|{_sheet.Frames}";
	}

	private void Rebuild()
	{
		_built = BuildKey();
		BuiltFile = _sheet.FileName;
		_frames = _builder.Build(_sheet, out _cell, ownTextures: true);
		if (_frames is not null && _frames.GetFrameCount(GifSprite.Animation) == 0)
			_frames = null;

		_index = 0;
		_time = 0;
		_patch.Texture = _frames?.GetFrameTexture(GifSprite.Animation, 0);
		_patch.Visible = _frames is not null;
		_placeholder.Visible = _frames is null;
		Apply();
	}

	private void Apply()
	{
		if (!IsInsideTree())
			return;

		_patch.TextureFilter = _sheet.Pixelated ? TextureFilterEnum.Nearest : TextureFilterEnum.ParentNode;
		_patch.DrawCenter = _style.DrawCenter;
		_patch.AxisStretchHorizontal = Mode(_style.TileHorizontal);
		_patch.AxisStretchVertical = Mode(_style.TileVertical);
		SetBorders();

		// Drawn smaller and scaled up, so the borders get thicker but the box keeps its size.
		float scale = _style.ImageScale;
		_patch.Size = Size / scale;
		_patch.Scale = new Vector2(_flipH ? -scale : scale, _flipV ? -scale : scale);
		_patch.Position = new Vector2(_flipH ? Size.X : 0, _flipV ? Size.Y : 0);

		if (_guides.Visible)
			_guides.QueueRedraw();
	}

	private void DrawGuides()
	{
		if (_frames is null)
			return;

		// Lines stay a pixel of the screen thick, however the widget is scaled.
		Vector2 pixel = Vector2.One / GetGlobalTransform().Scale.Abs().Max(new Vector2(0.01f, 0.01f));
		float scale = _style.ImageScale;
		float[] xs = [_borders.X * scale, Size.X - _borders.Z * scale];
		float[] ys = [_borders.Y * scale, Size.Y - _borders.W * scale];

		foreach (float x in xs)
		{
			float at = Mathf.Clamp(_flipH ? Size.X - x : x, 0, Size.X);
			_guides.DrawLine(new Vector2(at, 0), new Vector2(at, Size.Y), Colors.Black, pixel.X * 3);
			_guides.DrawLine(new Vector2(at, 0), new Vector2(at, Size.Y), GuideColor, pixel.X);
		}

		foreach (float y in ys)
		{
			float at = Mathf.Clamp(_flipV ? Size.Y - y : y, 0, Size.Y);
			_guides.DrawLine(new Vector2(0, at), new Vector2(Size.X, at), Colors.Black, pixel.Y * 3);
			_guides.DrawLine(new Vector2(0, at), new Vector2(Size.X, at), GuideColor, pixel.Y);
		}
	}

	// Tile fits whole tiles to the space, so none is cut off at the end.
	private static NinePatchRect.AxisStretchMode Mode(bool tile)
	{
		return tile ? NinePatchRect.AxisStretchMode.TileFit : NinePatchRect.AxisStretchMode.Stretch;
	}

	// Borders that together are wider than the picture shrink to fit it.
	private void SetBorders()
	{
		(int left, int right) = Fit(_style.BorderLeft, _style.BorderRight, _cell.X);
		(int top, int bottom) = Fit(_style.BorderTop, _style.BorderBottom, _cell.Y);
		_patch.PatchMarginLeft = left;
		_patch.PatchMarginRight = right;
		_patch.PatchMarginTop = top;
		_patch.PatchMarginBottom = bottom;
		_borders = new Vector4(left, top, right, bottom);
	}

	private static (int, int) Fit(int start, int end, float whole)
	{
		if (whole <= 0 || start + end <= whole)
			return (start, end);

		float shrink = whole / (start + end);
		return (Mathf.FloorToInt(start * shrink), Mathf.FloorToInt(end * shrink));
	}

	// Each frame lasts as long as the sheet says: a GIF's frames as the file says,
	// a PNG's as long as one frame per second of the frames per second.
	private void Play(double delta)
	{
		if (_frames is null || _frames.GetFrameCount(GifSprite.Animation) < 2)
			return;

		int count = _frames.GetFrameCount(GifSprite.Animation);
		if (!_sheet.IsGif)
			_frames.SetAnimationSpeed(GifSprite.Animation, _sheet.Fps);

		double speed = _frames.GetAnimationSpeed(GifSprite.Animation) * (_sheet.IsGif ? _sheet.Speed : 1);
		_time += delta;

		// A long frame, or a slow computer, can skip frames; the loop ends as time runs out.
		for (int guard = 0; guard < count; guard++)
		{
			double duration = _frames.GetFrameDuration(GifSprite.Animation, _index) / speed;
			if (_time < duration)
				break;

			_time -= duration;
			_index = (_index + 1) % count;
		}

		_patch.Texture = _frames.GetFrameTexture(GifSprite.Animation, _index);
	}

	// Says there is no picture yet, so an empty box isn't taken for a bug.
	private void BuildPlaceholder()
	{
		var fill = new ColorRect { Color = new Color(0, 0, 0, 0.4f), MouseFilter = MouseFilterEnum.Ignore };
		_placeholder.AddChild(fill);
		fill.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);

		var label = new Label
		{
			Text = "Image frame\nDrop a PNG or GIF here, or choose one in the properties",
			HorizontalAlignment = HorizontalAlignment.Center,
			VerticalAlignment = VerticalAlignment.Center,
			// A small box cuts the text off instead of growing around it.
			ClipText = true,
			MouseFilter = MouseFilterEnum.Ignore,
		};
		_placeholder.AddChild(label);
		label.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
		_placeholder.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
	}
}
