using Godot;

// What a layer needs after a frame: nothing, its origin moved, or all of it given again.
public enum PictureChange { None, Scroll, Reload }

// One image of a Surface, drawn by surface.gdshader: its texture, how far it has scrolled,
// and the shader inputs named after the layer ("picture" or "mask"). A Surface has two:
// the picture it is filled with, and the mask that cuts it (issue #13).
public class PictureLayer
{
	private readonly ShaderMaterial _material;
	private readonly string _name;
	private Texture2D _texture;
	// As stored, and as it shows once turned.
	private Vector2 _fileSize;
	private Vector2 _textureSize;
	// The file the texture was loaded for. Also set when it failed, so it isn't tried every frame.
	private string _loadedFile = "";
	// How far the picture has scrolled, in box pixels, wrapped to one period.
	private Vector2 _scroll;

	public PictureLayer(ShaderMaterial material, string name)
	{
		_material = material;
		_name = name;
	}

	// True once a file was tried and gave nothing: it is missing or can't be read.
	public bool Broken => Style != null && Style.FileName != "" && _loadedFile == Style.FileName && _texture == null;

	// Null for no layer.
	public TextureStyle Style { get; set; }

	// True while there is a style but its file has no usable image.
	public bool Missing => Style != null && _texture == null;

	// Moves the scroll on, and says what has to be given to the shader: a new file needs
	// Apply, a scroll only Move.
	public PictureChange Advance(double delta, Vector2 box)
	{
		if (Style == null)
			return PictureChange.None;

		if (_loadedFile != Style.FileName)
			return PictureChange.Reload;

		if (_texture == null)
			return PictureChange.None;

		// Stopped: back to where it rests, not wherever the scroll left it.
		if (Style.ScrollSpeed <= 0)
		{
			bool moved = _scroll != Vector2.Zero;
			_scroll = Vector2.Zero;
			return moved ? PictureChange.Scroll : PictureChange.None;
		}

		_scroll += Style.ScrollVector * Style.ScrollSpeed * (float)delta;
		Wrap(box);
		return PictureChange.Scroll;
	}

	// Only where the picture starts, which is all that a scroll changes.
	public void Move(Vector2 box)
	{
		(Vector2 origin, _) = TextureLayout.Place(box, _textureSize, Style, _scroll);
		_material.SetShaderParameter($"{_name}_origin", origin);
	}

	// Keeps the scroll within one period, so the number stays small however long it runs,
	// and isn't stale after a new scale, size or tiling.
	private void Wrap(Vector2 box)
	{
		(_, Vector2 extent) = TextureLayout.Place(box, _textureSize, Style, Vector2.Zero);
		Vector2 period = TextureLayout.Period(box, extent, Style);
		_scroll = new Vector2(Mathf.PosMod(_scroll.X, period.X), Mathf.PosMod(_scroll.Y, period.Y));
	}

	// Gives the texture back to TextureSource, as when the layer leaves the tree. The next
	// Apply loads it again.
	public void Release()
	{
		if (_texture != null)
			TextureSource.Release(_loadedFile);

		_texture = null;
		_loadedFile = "";
	}

	// Gives the shader what it needs; loads the texture first if the file changed.
	public void Apply(Vector2 box)
	{
		if (Style == null)
		{
			Release();
			_material.SetShaderParameter($"{_name}_on", false);
			return;
		}

		if (_loadedFile != Style.FileName)
		{
			Release();
			_loadedFile = Style.FileName;
			_texture = TextureSource.Load(_loadedFile, out _fileSize);
			_scroll = Vector2.Zero;
		}

		// Where it goes and how far it can be moved follow the picture as it shows.
		_textureSize = Style.Turned(_fileSize);
		Style.ImageSize = _textureSize;

		_material.SetShaderParameter($"{_name}_on", _texture != null);
		if (_texture == null)
			return;

		Wrap(box);
		(Vector2 origin, Vector2 extent) = TextureLayout.Place(box, _textureSize, Style, _scroll);
		_material.SetShaderParameter(_name, _texture);
		_material.SetShaderParameter($"{_name}_pixels", _texture);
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
