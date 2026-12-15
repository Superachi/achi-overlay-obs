using System;
using Godot;

// One image of a Surface, drawn by surface.gdshader: its frames, how far it has scrolled,
// and the shader inputs named after the layer ("picture" or "mask"). A Surface has two:
// the picture it is filled with, and the mask that cuts it (issue #13).
public class PictureLayer
{
	private readonly Settling<TextureKey> _cutting = new(0.2);
	private readonly ShaderMaterial _material;
	private readonly string _name;
	private readonly SpriteSheetClip _clip = new();
	// Whether it plays in step with the other layers showing these frames.
	private readonly Func<bool> _inStep;
	// What was loaded, once something was tried. Also set when it failed, so it isn't tried
	// every frame.
	private TextureKey? _loaded;
	private TextureFrames _frames;
	// The size of the picture as it shows, once turned.
	private Vector2 _textureSize;
	// How far the picture has scrolled, in box pixels, wrapped to one period.
	private Vector2 _scroll;
	// The direction it scrolled that far in.
	private float _direction;

	public PictureLayer(ShaderMaterial material, string name, Func<bool> inStep)
	{
		_inStep = inStep;
		_material = material;
		_name = name;
	}

	// True once a file was tried and gave nothing: it is missing or can't be read.
	public bool Broken => Style != null && Style.FileName != "" && _loaded?.File == Style.FileName && _frames == null;

	// Null for no layer.
	public TextureStyle Style { get; set; }

	// How many frames the file has as it is cut now: 0 until it is loaded, or if it can't be.
	public int FrameCount => _frames?.Frames.GetFrameCount(GifSprite.Animation) ?? 0;

	// True while there is a style but its file has no usable image.
	public bool Missing => Style is { Enabled: true } && _frames == null;

	// Plays and scrolls. True if the image has to be given again with Apply, as for a new
	// file or cutting.
	public bool Advance(double delta, Vector2 box)
	{
		if (Style is not { Enabled: true })
			return false;

		if (Outdated(delta))
			return true;

		if (_frames == null)
			return false;

		bool pinChanged = _clip.Pinned != Style.PinnedFrame;
		_clip.Pinned = Style.PinnedFrame;
		if (_clip.Advance(delta, Style.Sheet, _inStep()) || pinChanged)
			SetTexture();

		// Stopped: back to where it rests, not wherever the scroll left it. A 9-slice doesn't
		// scroll, and Apply has already put it in place.
		if (Style.Sliced || Style.ScrollSpeed <= 0)
		{
			if (!Style.Sliced && _scroll != Vector2.Zero)
			{
				_scroll = Vector2.Zero;
				Move(box);
			}

			return false;
		}

		// A new direction starts from where the picture rests.
		if (_direction != Style.ScrollDirection)
			(_direction, _scroll) = (Style.ScrollDirection, Vector2.Zero);

		_scroll += Style.ScrollVector * Style.ScrollSpeed * (float)delta;
		Wrap(box);
		Move(box);
		return false;
	}

	// A new file is loaded at once. Only the cutting changing waits for it to settle, after
	// which the old frames are let go.
	private bool Outdated(double delta)
	{
		TextureKey wanted = TextureKey.Of(Style.Sheet);
		if (_loaded?.File != wanted.File)
			return true;

		if (_loaded == wanted)
		{
			_cutting.Reset();
			return false;
		}

		if (!_cutting.Done(wanted, delta))
			return false;

		Release();
		return true;
	}

	// Only where the picture starts, which is all that a scroll changes.
	private void Move(Vector2 box)
	{
		(Vector2 origin, _) = TextureLayout.Place(box, _textureSize, Style, _scroll);
		_material.SetShaderParameter($"{_name}_origin", origin);
	}

	private void SetTexture()
	{
		_material.SetShaderParameter(_name, _clip.Current);
		_material.SetShaderParameter($"{_name}_pixels", _clip.Current);
	}

	// Keeps the scroll within one period, so the number stays small however long it runs,
	// and isn't stale after a new scale, size or tiling.
	private void Wrap(Vector2 box)
	{
		(_, Vector2 extent) = TextureLayout.Place(box, _textureSize, Style, Vector2.Zero);
		Vector2 period = TextureLayout.Period(box, extent, Style);
		_scroll = new Vector2(Mathf.PosMod(_scroll.X, period.X), Mathf.PosMod(_scroll.Y, period.Y));
	}

	// Gives the frames back to TextureSource, as when the layer leaves the tree. The next
	// Apply loads them again.
	public void Release()
	{
		if (_frames != null)
			TextureSource.Release(_loaded.Value);

		_frames = null;
		_loaded = null;
		_clip.Set(null);
	}

	private void Load()
	{
		TextureKey wanted = TextureKey.Of(Style.Sheet);
		// A new cutting of the same file waits for Advance, which lets the old frames go.
		if (_loaded?.File == wanted.File)
			return;

		Release();
		_loaded = wanted;
		_frames = TextureSource.Load(wanted);
		_clip.Set(_frames?.Frames);
	}

	// Gives the shader what it needs; loads the image first if there is none for the file.
	public void Apply(Vector2 box)
	{
		if (Style is not { Enabled: true })
		{
			Release();
			_material.SetShaderParameter($"{_name}_on", false);
			return;
		}

		Load();
		_material.SetShaderParameter($"{_name}_on", _frames != null);
		// Where it goes and how far it can be moved follow the picture as it shows.
		_textureSize = Style.Turned(_frames?.Size ?? Vector2.Zero);
		Style.ImageSize = _textureSize;
		Style.Sheet.ImageSize = _frames?.FileSize ?? Vector2I.Zero;
		if (_frames == null)
			return;

		// So a new layer in step doesn't flash the first frame.
		_clip.Pinned = Style.PinnedFrame;
		_clip.Advance(0, Style.Sheet, _inStep());
		SetTexture();
		_material.SetShaderParameter($"{_name}_sharp", Style.Pixelated);
		// In pixels of the picture, of which a texture can have more: an SVG's is drawn larger.
		_material.SetShaderParameter($"{_name}_blur",
			Style.Blur * _clip.Current.GetWidth() / _frames.Size.X);
		_material.SetShaderParameter($"{_name}_turn", Style.Rotation / 90);
		_material.SetShaderParameter($"{_name}_flip", Flags(Style.FlipHorizontally, Style.FlipVertically));
		_material.SetShaderParameter($"{_name}_sliced", Style.Sliced);
		if (Style.Sliced)
			Slice(box);
		else
			Place(box);

		if (_name == "mask")
			_material.SetShaderParameter("mask_invert", Style.Invert);
	}

	// Fitted, tiled or scrolled.
	private void Place(Vector2 box)
	{
		Wrap(box);
		(Vector2 origin, Vector2 extent) = TextureLayout.Place(box, _textureSize, Style, _scroll);
		_material.SetShaderParameter($"{_name}_origin", origin);
		_material.SetShaderParameter($"{_name}_extent", extent);
		_material.SetShaderParameter($"{_name}_tile", Flags(Style.TileHorizontally, Style.TileVertically));
	}

	// As a 9-slice.
	private void Slice(Vector2 box)
	{
		NineSliceStyle slice = Style.Slice;
		_scroll = Vector2.Zero;
		_material.SetShaderParameter($"{_name}_extent", _textureSize);
		_material.SetShaderParameter($"{_name}_tile", Flags(slice.TileHorizontal, slice.TileVertical));
		_material.SetShaderParameter($"{_name}_borders", slice.Fitted(_textureSize, box));
		_material.SetShaderParameter($"{_name}_slice_scale", (float)slice.ImageScale);
		_material.SetShaderParameter($"{_name}_center", slice.DrawCenter);
	}

	// 1 or 0 per axis, as the shader takes them.
	private static Vector2 Flags(bool x, bool y) => new(x ? 1 : 0, y ? 1 : 0);
}
