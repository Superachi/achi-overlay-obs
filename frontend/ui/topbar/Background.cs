using Godot;

// What is behind the widgets: the normal background, or nothing, with a
// checkerboard that shows this window sits in front of something else.
// See docs/ai-specs/TransparentMode.md.
public partial class Background : CanvasLayer
{
	public const int DefaultGridSize = 40;
	public const float DefaultGridTransparency = 0.5f;
	// Below the widgets and all UI.
	private const int BackgroundLayer = -100;

	private readonly Checkerboard _grid = new() { Visible = false };
	private bool _transparent;
	private float _gridTransparency = DefaultGridTransparency;

	public Background() => Layer = BackgroundLayer;

	public bool Transparent
	{
		get => _transparent;
		set
		{
			_transparent = value;
			Window window = GetWindow();
			window.Transparent = value;
			window.TransparentBg = value;
			ShowGrid();
		}
	}

	// The side of one square.
	public int GridSize
	{
		get => _grid.Square;
		set => _grid.Square = value;
	}

	public Color GridColor1
	{
		get => _grid.Color1;
		set => _grid.Color1 = value;
	}

	public Color GridColor2
	{
		get => _grid.Color2;
		set => _grid.Color2 = value;
	}

	// 0 is solid, 1 is no grid.
	public float GridTransparency
	{
		get => _gridTransparency;
		set
		{
			_gridTransparency = value;
			ShowGrid();
		}
	}

	public override void _Ready()
	{
		_grid.Square = DefaultGridSize;
		AddChild(_grid);
		_grid.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
		ShowGrid();
	}

	private void ShowGrid()
	{
		_grid.Visible = _transparent && _gridTransparency < 1;
		_grid.Modulate = new Color(1, 1, 1, 1 - _gridTransparency);
	}
}
