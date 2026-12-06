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
	private readonly DropZone _zone = new();

	private SpriteFrames _frames;
	// The size of one picture of the sheet, in pixels.
	private Vector2 _cell;
	// What the frames were last built for.
	private (string, int, int, int) _built;
	// How long the cutting has to stay the same before the cells are cut again, so a
	// slider being dragged doesn't cut them at every step.
	private const double Settle = 0.2;

	// How long the cutting has differed from what was built, and as what it was last seen.
	private double _unsettled;
	private (string, int, int, int) _seen;
	private int _index;
	private double _time;
	private readonly NineSliceGuides _guides;
	// The borders as drawn, in pixels of the image: left, top, right, bottom.
	private Vector4 _borders;
	private bool _flipH;
	private bool _flipV;
	// What Apply last did it for.
	private (bool, bool, bool, bool, int, int, int, int, int, bool, bool, Vector2, Vector2, SpriteFrames)? _applied;

	public NineSlice(SpriteSheet sheet, NineSliceStyle style)
	{
		_sheet = sheet;
		_style = style;
		MouseFilter = MouseFilterEnum.Ignore;
		// A box smaller than the picture's borders can't spill over its edge.
		ClipContents = true;
		BuildPlaceholder();
		Resized += Apply;
		_guides = new NineSliceGuides(style);
	}

	// Draws lines where the borders cut the picture, to help setting them. For edit mode.
	public bool ShowGuides
	{
		get => _guides.Visible;
		set => _guides.Visible = value;
	}

	// The drag of the guide at the mouse, or null. Only while the guides show.
	public WidgetDrag GuideDragAt(OverlayWidget widget, Vector2 mouse) => _guides.DragAt(widget, mouse);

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
		FollowFile(delta);

		// A hint for edit mode only: on stream an empty frame shows nothing.
		_placeholder.Visible = _frames is null && EditMode.Editing;
		Apply();
		Play(delta);
		ShowDropHint();
	}

	// What needs new frames: the file and the cutting. The rest is applied as it is.
	private (string, int, int, int) BuildKey()
	{
		return (_sheet.FileName, _sheet.CellWidth, _sheet.CellHeight, _sheet.Frames);
	}

	// A new file is built at once. Only the cutting changing waits for it to settle.
	private void FollowFile(double delta)
	{
		if (_built == BuildKey())
		{
			_unsettled = 0;
			return;
		}

		// Changing again starts the wait over.
		(string, int, int, int) now = BuildKey();
		_unsettled = now == _seen ? _unsettled + delta : 0;
		_seen = now;
		if (BuiltFile != _sheet.FileName || _unsettled >= Settle)
			Rebuild();
	}

	private void Rebuild()
	{
		_unsettled = 0;
		_built = BuildKey();
		BuiltFile = _sheet.FileName;
		_frames = _builder.Build(_sheet, out _cell, ownTextures: true);
		if (_frames is not null && _frames.GetFrameCount(GifSprite.Animation) == 0)
			_frames = null;

		_index = 0;
		_time = 0;
		_patch.Texture = _frames?.GetFrameTexture(GifSprite.Animation, 0);
		_patch.Visible = _frames is not null;
		Apply();
	}

	// Only does anything once something it depends on changed.
	private void Apply()
	{
		if (!IsInsideTree())
			return;

		var look = (_sheet.Pixelated, _style.DrawCenter, _style.TileHorizontal, _style.TileVertical,
			_style.BorderLeft, _style.BorderTop, _style.BorderRight, _style.BorderBottom,
			_style.ImageScale, _flipH, _flipV, Size, _cell, _frames);
		if (look.Equals(_applied))
			return;

		_applied = look;
		_patch.TextureFilter = _sheet.Pixelated ? TextureFilterEnum.Nearest : TextureFilterEnum.ParentNode;
		_patch.DrawCenter = _style.DrawCenter;
		_patch.AxisStretchHorizontal = Mode(_style.TileHorizontal);
		_patch.AxisStretchVertical = Mode(_style.TileVertical);
		SetBorders();

		// Drawn smaller and scaled up, so the borders get thicker but the box keeps its size.
		float scale = _style.ImageScale;
		_patch.Size = Size / scale;
		_patch.Scale = new Vector2(_flipH ? -scale : scale, _flipV ? -scale : scale);
		// From the patch's real size, in case Godot made it larger than asked for.
		Vector2 drawn = _patch.Size * scale;
		_patch.Position = new Vector2(_flipH ? drawn.X : 0, _flipV ? drawn.Y : 0);

		_guides.Update(_borders, _flipH, _flipV, _frames is not null, _cell);
	}

	// Tile fits whole tiles to the space, so none is cut off at the end.
	private static NinePatchRect.AxisStretchMode Mode(bool tile)
	{
		return tile ? NinePatchRect.AxisStretchMode.TileFit : NinePatchRect.AxisStretchMode.Stretch;
	}

	// Borders that together are wider than the picture, or than the box once scaled
	// up, shrink to fit it.
	private void SetBorders()
	{
		float scale = _style.ImageScale;
		(int left, int right) = Fit(_style.BorderLeft, _style.BorderRight, Room(_cell.X, Size.X / scale));
		(int top, int bottom) = Fit(_style.BorderTop, _style.BorderBottom, Room(_cell.Y, Size.Y / scale));
		_patch.PatchMarginLeft = left;
		_patch.PatchMarginRight = right;
		_patch.PatchMarginTop = top;
		_patch.PatchMarginBottom = bottom;
		_borders = new Vector4(left, top, right, bottom);
	}

	// The smaller of the picture and the box, both in pixels of the image.
	private static float Room(float cell, float box) => cell > 0 ? Mathf.Min(cell, box) : box;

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
		if (!_sheet.IsGif && _frames.GetAnimationSpeed(GifSprite.Animation) != _sheet.Fps)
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

	// Says there is no picture yet, as the image fields of menus do: a drop zone.
	private void BuildPlaceholder()
	{
		_placeholder.ClipContents = true;
		_placeholder.AddChild(_zone);
		_zone.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
		_zone.MouseFilter = MouseFilterEnum.Ignore;

		var icon = new TextureRect
		{
			Texture = Icons.Load("upload"),
			StretchMode = TextureRect.StretchModeEnum.KeepCentered,
			MouseFilter = MouseFilterEnum.Ignore,
		};
		var text = new Label
		{
			Text = "Drag a PNG or GIF here",
			HorizontalAlignment = HorizontalAlignment.Center,
			// Wraps in a narrow box instead of being cut off.
			AutowrapMode = TextServer.AutowrapMode.WordSmart,
			MouseFilter = MouseFilterEnum.Ignore,
		};
		var rows = new VBoxContainer { Alignment = BoxContainer.AlignmentMode.Center };
		rows.AddChild(icon);
		rows.AddChild(text);
		_zone.AddChild(rows);
		_zone.Tinted = [icon, text];
		_placeholder.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
	}

	// Lights up while a file this takes is dragged over it.
	private void ShowDropHint()
	{
		_zone.Hovered = _placeholder.Visible && !Modal.Blocks(this)
			&& FileDrag.Files is [string first, ..]
			&& first.GetExtension().ToLowerInvariant() is "png" or "gif"
			&& _zone.GetGlobalRect().HasPoint(DropPoint.In(this))
			&& !FloatingPanel.Hides(this, DropPoint.In(this));
	}
}
