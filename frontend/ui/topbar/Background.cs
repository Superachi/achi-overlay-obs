using System;
using System.Runtime.InteropServices;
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
	private bool _focused = true;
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
		CheckFocus();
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

	// Focus changes only re-apply; they never save. Checked every frame: the
	// signals miss the file picker (it has focus, but is ours) and the start.
	private void CheckFocus()
	{
		bool focused = IsOurWindowInFront();
		if (focused == _focused)
			return;

		_focused = focused;
		if (_settings.ClearWhenUnfocused)
			_log.Debug("Background {State}: the overlay {Focus} focus.",
				focused ? "restored" : "cleared", focused ? "has" : "lost");
		Apply();
	}

	// True while the foreground window belongs to this process, which includes
	// the file picker. Files being dragged in count too: Explorer has focus then.
	private static bool IsOurWindowInFront()
	{
		if (FileDrag.Files is not null)
			return true;

		if (!OperatingSystem.IsWindows())
			return Engine.GetMainLoop() is SceneTree tree && tree.Root.HasFocus();

		IntPtr front = GetForegroundWindow();
		if (front == IntPtr.Zero)
			return true;

		GetWindowThreadProcessId(front, out uint process);
		return process == (uint)System.Environment.ProcessId;
	}

	[DllImport("user32.dll")]
	private static extern IntPtr GetForegroundWindow();

	[DllImport("user32.dll")]
	private static extern uint GetWindowThreadProcessId(IntPtr window, out uint process);

	private void Apply()
	{
		bool cleared = _settings.ClearWhenUnfocused && !_focused;
		bool transparent = _settings.Transparent || cleared;

		Window window = GetWindow();
		window.Transparent = transparent;
		window.TransparentBg = transparent;

		_grid.Square = _settings.GridSize;
		_grid.Color1 = _settings.GridColor1;
		_grid.Color2 = _settings.GridColor2;
		_grid.Visible = _settings.Transparent && !cleared && _settings.GridTransparency < 1;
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
