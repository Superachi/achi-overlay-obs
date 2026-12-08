using Godot;

// A stored image at a chosen size, for a container to lay out: its minimum size is the
// picture's, scaled so the longest side is LongestSide. No image, no size.
// Spec: https://github.com/Superachi/achi-overlay-obs/issues/16
public partial class IconView : Control
{
	private static readonly Logger _log = Log.For("Image");

	// An SVG is drawn into pixels at one of these steps, so that scaling the widget
	// doesn't redraw it every frame.
	private const int SmallestRaster = 64;
	private const int LargestRaster = 2048;
	// Redrawing a big one takes long enough to notice, so it waits until the size has
	// stopped changing for this long. Meanwhile the old pixels are stretched.
	private const double SettleSeconds = 0.25;

	// How long the size has been the same.
	private double _settled;
	private string _file = "";
	private float _longestSide = 64;
	private float _shownScale = 1;
	private CanvasItem _content;
	// The picture's own size.
	private Vector2 _natural;
	// The longest side the SVG was last rasterised at; 0 for other pictures.
	private int _raster;

	public IconView()
	{
		MouseFilter = MouseFilterEnum.Ignore;
		// Smooth when scaled down, which the textures' mipmaps are made for.
		TextureFilter = TextureFilterEnum.LinearWithMipmaps;
	}

	public override void _Process(double delta)
	{
		// Only an SVG has a raster to redraw.
		if (_content == null || _raster == 0 || _raster == WantedRaster())
			return;

		_settled += delta;
		if (_settled >= SettleSeconds)
			Reload();
	}

	// A plain file name in ImageContent.Folder, or empty for none.
	public string File
	{
		get => _file;
		set
		{
			if (_file == value)
				return;

			_file = value;
			Reload();
		}
	}

	// In pixels, of the picture's longer side.
	public float LongestSide
	{
		get => _longestSide;
		set { _longestSide = value; Resize(); }
	}

	// How much bigger or smaller than that it ends up on screen, to keep an SVG sharp.
	public float ShownScale
	{
		get => _shownScale;
		set
		{
			if (_shownScale == value)
				return;

			_shownScale = value;
			Resize();
		}
	}

	public bool HasImage => _content != null;

	private int WantedRaster() => Mathf.Clamp(
		(int)Mathf.NearestPo2(Mathf.CeilToInt(_longestSide * _shownScale)), SmallestRaster, LargestRaster);

	private bool IsSvg => _file.GetExtension().ToLowerInvariant() == "svg";

	private void Reload()
	{
		_content?.QueueFree();
		_content = null;
		_natural = Vector2.Zero;
		_raster = IsSvg ? WantedRaster() : 0;

		if (_file != "")
		{
			string path = ImageContent.Folder + _file;
			if (!FileAccess.FileExists(path))
				_log.Warning("Icon \"{File}\" is missing, so none is shown.", _file);
			else
				// Logs why, if it can't be drawn.
				_content = ImageContent.Create(path, out _natural, _raster);
		}

		if (_content != null)
		{
			AddChild(_content);
			_log.Debug("Loaded icon \"{File}\".", _file);
		}

		Resize();
	}

	private void Resize()
	{
		_settled = 0;
		if (_content == null)
		{
			CustomMinimumSize = Vector2.Zero;
			return;
		}

		float scale = _longestSide / Mathf.Max(_natural.X, _natural.Y);
		Vector2 size = (_natural * scale).Round().Max(Vector2.One);
		CustomMinimumSize = size;

		if (_content is Control still)
			still.Size = size;
		else if (_content is Node2D animated)
			animated.Scale = size / _natural;
	}
}
