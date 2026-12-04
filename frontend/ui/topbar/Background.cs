using Godot;

// What is behind the widgets: the normal background, or nothing, with a
// checkerboard that shows this window sits in front of something else.
// Changes are saved in the config file.
// See docs/ai-specs/TransparentMode.md.
public partial class Background : CanvasLayer
{
	// Below the widgets and all UI.
	private const int BackgroundLayer = -100;

	private readonly Checkerboard _grid = new();
	private readonly BackgroundConfig _settings;
	private bool _unsaved;

	// Godot needs a constructor without parameters.
	public Background() : this(new BackgroundConfig()) { }

	public Background(BackgroundConfig settings)
	{
		_settings = settings;
		Layer = BackgroundLayer;
	}

	public bool Transparent
	{
		get => _settings.Transparent;
		set
		{
			_settings.Transparent = value;
			Change();
		}
	}

	// The side of one square.
	public int GridSize
	{
		get => _settings.GridSize;
		set
		{
			_settings.GridSize = value;
			Change();
		}
	}

	// 0 is solid, 1 is no grid.
	public float GridTransparency
	{
		get => _settings.GridTransparency;
		set
		{
			_settings.GridTransparency = value;
			Change();
		}
	}

	public Color GridColor1
	{
		get => _settings.GridColor1;
		set
		{
			_settings.GridColor1 = value;
			Change();
		}
	}

	public Color GridColor2
	{
		get => _settings.GridColor2;
		set
		{
			_settings.GridColor2 = value;
			Change();
		}
	}

	public override void _Ready()
	{
		AddChild(_grid);
		_grid.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
		Apply();
	}

	// Not while a button is held: a slider being dragged changes every frame.
	public override void _Process(double delta)
	{
		if (!Input.IsMouseButtonPressed(MouseButton.Left))
			Save();
	}

	// In case the game closes before the next frame.
	public override void _ExitTree()
	{
		Save();
	}

	private void Change()
	{
		_unsaved = true;
		Apply();
	}

	private void Apply()
	{
		Window window = GetWindow();
		window.Transparent = _settings.Transparent;
		window.TransparentBg = _settings.Transparent;

		_grid.Square = _settings.GridSize;
		_grid.Color1 = _settings.GridColor1;
		_grid.Color2 = _settings.GridColor2;
		_grid.Visible = _settings.Transparent && _settings.GridTransparency < 1;
		_grid.Modulate = new Color(1, 1, 1, 1 - _settings.GridTransparency);
	}

	private void Save()
	{
		if (!_unsaved)
			return;

		_unsaved = false;
		ConfigLoader.SaveBackground(_settings);
	}
}
