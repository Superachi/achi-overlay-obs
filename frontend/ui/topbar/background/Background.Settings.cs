using Godot;

// What the panel changes. Each change shows at once and is saved.
public partial class Background
{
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

	public PatternStyle Pattern
	{
		get => _settings.Pattern;
		set
		{
			_settings.Pattern = value;
			Change();
		}
	}

	// The side of one square, or the width of one stripe.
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
}
