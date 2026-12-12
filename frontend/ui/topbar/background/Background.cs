using System;
using Godot;

// What is behind the widgets: the normal background, or nothing, with a
// checkerboard that shows this window sits in front of something else.
// Changes are saved in the config file.
// See docs/ai-specs/TransparentMode.md and issue #86 (Clear when unfocused).
public partial class Background : CanvasLayer
{
	// Below the widgets and all UI.
	private const int BackgroundLayer = -100;

	private static readonly Logger _log = Log.For("Window");
	private static readonly Logger _dataLog = Log.For("Data");

	private readonly Checkerboard _grid = new();
	private readonly ColorRect _cover = new() { MouseFilter = Control.MouseFilterEnum.Ignore };
	private readonly FocusFade _fade = new();
	private readonly BackgroundConfig _settings;
	private bool _unsaved;

	// True when the background starts to clear, as another program has focus,
	// and false when it starts to come back.
	public event Action<bool> ClearingChanged;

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

	// Clears the background, grid included, while another program has focus.
	public bool ClearWhenUnfocused
	{
		get => _settings.ClearWhenUnfocused;
		set
		{
			if (_settings.ClearWhenUnfocused == value)
				return;

			_settings.ClearWhenUnfocused = value;
			_dataLog.Info("Clear when unfocused set to {Value}.", value);
			Change();
		}
	}

	// Seconds without focus before the background starts to fade.
	public float FadeDelay
	{
		get => _settings.FadeDelay;
		set
		{
			_settings.FadeDelay = value;
			Change();
		}
	}

	// Seconds fading out takes; 0 is at once.
	public float FadeOutTime
	{
		get => _settings.FadeOutTime;
		set
		{
			_settings.FadeOutTime = value;
			Change();
		}
	}

	// Seconds fading back in takes; 0 is at once.
	public float FadeInTime
	{
		get => _settings.FadeInTime;
		set
		{
			_settings.FadeInTime = value;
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
		AddChild(_cover);
		_cover.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
		AddChild(_grid);
		_grid.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
		Apply();
	}

	// Not while a button is held: a slider being dragged changes every frame.
	public override void _Process(double delta)
	{
		Fade(delta);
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

	// Fading only re-applies; it never saves.
	private void Fade(double delta)
	{
		bool focused = _fade.Focused;
		float amount = _fade.Amount;
		bool clearing = _fade.Clearing;
		_fade.Update(delta, _settings.ClearWhenUnfocused,
			_settings.FadeDelay,
			_settings.FadeOutTime, _settings.FadeInTime);

		if (_settings.ClearWhenUnfocused && focused != _fade.Focused)
			_log.Debug("The overlay {Focus} focus; its background follows.",
				_fade.Focused ? "has" : "lost");
		if (clearing != _fade.Clearing)
			ClearingChanged?.Invoke(_fade.Clearing);
		if (amount != _fade.Amount)
			Apply();
	}

	private void Apply()
	{
		float cleared = _fade.Amount;
		bool transparent = _settings.Transparent || cleared > 0;

		Window window = GetWindow();
		window.Transparent = transparent;
		window.TransparentBg = transparent;

		// Stands in for the normal background while that fades out.
		Color normal = RenderingServer.GetDefaultClearColor();
		_cover.Color = new Color(normal, normal.A * (1 - cleared));
		_cover.Visible = !_settings.Transparent && cleared > 0 && cleared < 1;

		float opacity = (1 - _settings.GridTransparency) * (1 - cleared);
		_grid.Square = _settings.GridSize;
		_grid.Color1 = _settings.GridColor1;
		_grid.Color2 = _settings.GridColor2;
		_grid.Visible = _settings.Transparent && opacity > 0;
		_grid.Modulate = new Color(1, 1, 1, opacity);
	}

	private void Save()
	{
		if (!_unsaved)
			return;

		_unsaved = false;
		ConfigLoader.SaveBackground(_settings);
	}
}
