using Godot;

// One image of a Surface, drawn by surface.gdshader: its frames, how far it has scrolled,
// and the shader inputs named after the layer ("picture" or "mask"). A Surface has two:
// the picture it is filled with, and the mask that cuts it (issue #13).
public class PictureLayer
{
	// How long the cutting has to stay the same before the cells are cut again, so a
	// slider being dragged doesn't cut them at every step.
	private const double Settle = 0.2;

	private readonly ShaderMaterial _material;
	private readonly string _name;
	private readonly SpriteSheetClip _clip = new();
	// What was loaded, once something was tried. Also set when it failed, so it isn't tried
	// every frame.
	private TextureKey? _loaded;
	private TextureFrames _frames;
	// The size of the picture as it shows, once turned.
	private Vector2 _textureSize;
	// How far the picture has scrolled, in box pixels, wrapped to one period.
	private Vector2 _scroll;
	// A cutting that differs from what is loaded, and for how long it has stayed the same.
	private TextureKey _seen;
	private double _unsettled;

	public PictureLayer(ShaderMaterial material, string name)
	{
		_material = material;
		_name = name;
	}

	// True once a file was tried and gave nothing: it is missing or can't be read.
	public bool Broken => Style != null && Style.FileName != "" && _loaded?.File == Style.FileName && _frames == null;

	// Null for no layer.
	public TextureStyle Style { get; set; }

	// True while there is a style but its file has no usable image.
	public bool Missing => Style != null && _frames == null;

	// Plays and scrolls. True if the image has to be given again with Apply, as for a new
	// file or cutting.
	public bool Advance(double delta, Vector2 box)
	{
		if (Style == null)
			return false;

		if (Outdated(delta))
			return true;

		if (_frames == null)
			return false;

		if (_clip.Advance(delta, Style.Sheet))
			SetTexture();

		// Stopped: back to where it rests, not wherever the scroll left it.
		if (Style.ScrollSpeed <= 0)
		{
			if (_scroll != Vector2.Zero)
			{
				_scroll = Vector2.Zero;
				Move(box);
			}

			return false;
		}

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
			_unsettled = 0;
			return false;
		}

		// Changing again starts the wait over.
		_unsettled = wanted == _seen ? _unsettled + delta : 0;
		_seen = wanted;
		if (_unsettled < Settle)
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
		if (Style == null)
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

		Wrap(box);
		(Vector2 origin, Vector2 extent) = TextureLayout.Place(box, _textureSize, Style, _scroll);
		SetTexture();
		_material.SetShaderParameter($"{_name}_sharp", Style.Pixelated);
		_material.SetShaderParameter($"{_name}_origin", origin);
		_material.SetShaderParameter($"{_name}_extent", extent);
		_material.SetShaderParameter($"{_name}_tile",
			new Vector2(Style.TileHorizontally ? 1 : 0, Style.TileVertically ? 1 : 0));
		_material.SetShaderParameter($"{_name}_turn", Style.Rotation / 90);
		_material.SetShaderParameter($"{_name}_flip",
			new Vector2(Style.FlipHorizontally ? 1 : 0, Style.FlipVertically ? 1 : 0));
		if (_name == "mask")
			_material.SetShaderParameter("mask_invert", Style.Invert);
	}
}
