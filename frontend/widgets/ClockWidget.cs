using Godot;

// The local time in a see-through black box.
public partial class ClockWidget : OverlayWidget
{
	public const float DefaultBoxTransparency = 0.3f;

	// Looks defined in theme.tres. Solid there: its see-through comes from us.
	private readonly Panel _box = new() { ThemeTypeVariation = "ClockPanel" };
	// Looks defined in theme.tres.
	private readonly Label _time = new()
	{
		ThemeTypeVariation = "ClockLabel",
		HorizontalAlignment = HorizontalAlignment.Center,
		VerticalAlignment = VerticalAlignment.Center
	};
	private float _boxTransparency;
	private float _textTransparency;

	public const string TypeId = "clock";
	protected override string Type => TypeId;

	// Mirrored time would be unreadable.
	public override bool CanFlipHorizontally => false;
	public override bool CanFlipVertically => false;

	public ClockWidget()
	{
		Size = new Vector2(200, 80);
		BoxTransparency = DefaultBoxTransparency;
	}

	// The box and the text each have their own, instead of one for the widget.
	public override bool HasTransparency => false;

	// 0 is solid, 1 is invisible.
	public float BoxTransparency
	{
		get => _boxTransparency;
		set
		{
			_boxTransparency = Mathf.Clamp(value, 0, 1);
			_box.Modulate = new Color(1, 1, 1, 1 - _boxTransparency);
		}
	}

	public float TextTransparency
	{
		get => _textTransparency;
		set
		{
			_textTransparency = Mathf.Clamp(value, 0, 1);
			_time.Modulate = new Color(1, 1, 1, 1 - _textTransparency);
		}
	}

	public override void _Ready()
	{
		Content.AddChild(_box);
		_box.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);

		Content.AddChild(_time);
		_time.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
		ShowTime();
	}

	public override void _Process(double delta)
	{
		ShowTime();
	}

	// The label only redraws when the text differs, so every frame is fine.
	private void ShowTime()
	{
		// "HH:MM:SS" without the seconds.
		_time.Text = Time.GetTimeStringFromSystem()[..5];
	}

	public override void Load(ConfigFile file)
	{
		base.Load(file);

		string section = Name;
		BoxTransparency = file.GetValue(section, "box_transparency", BoxTransparency).AsSingle();
		TextTransparency = file.GetValue(section, "text_transparency", TextTransparency).AsSingle();
	}

	public override void Save(ConfigFile file)
	{
		base.Save(file);

		string section = Name;
		file.SetValue(section, "box_transparency", BoxTransparency);
		file.SetValue(section, "text_transparency", TextTransparency);
	}
}
