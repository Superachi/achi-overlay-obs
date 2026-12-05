using Godot;

// The local time in a see-through black box.
public partial class ClockWidget : OverlayWidget
{
	public const float DefaultBoxTransparency = 0.3f;

	// Looks defined in theme.tres. Solid there: its see-through comes from us.
	private readonly Panel _box = new() { ThemeTypeVariation = "ClockPanel" };
	private readonly CenteredText _time;
	private float _boxTransparency;

	// How the time looks, and how its digits move.
	public TextStyle Style { get; } = new();
	public TextAnimation Letters { get; } = new();

	public const string TypeId = "clock";
	protected override string Type => TypeId;

	// Mirrored time would be unreadable.
	public override bool CanFlipHorizontally => false;
	public override bool CanFlipVertically => false;

	public ClockWidget()
	{
		Size = new Vector2(200, 80);
		BoxTransparency = DefaultBoxTransparency;
		_time = new CenteredText(Style, Letters);
		// Or a big size breaks the time over two lines: it sticks out on both sides instead.
		_time.Label.AutowrapMode = TextServer.AutowrapMode.Off;
		_time.GrowHorizontal = GrowDirection.Both;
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

	// Only a different time builds the text again, so every frame is fine.
	private void ShowTime()
	{
		// "HH:MM:SS" without the seconds.
		_time.Value = Time.GetTimeStringFromSystem()[..5];
	}

	public override ConfigTab[] ConfigTabs(WidgetActions actions)
	{
		return [
			new ConfigTab("Text", [
				new ConfigGroup(null, TextStyleRows.Create(Style, (property, value, scrolled) =>
					actions.SetSetting(this, Style, property, value, scrolled))),
			], "How the time looks"),
			new ConfigTab("Animation", TextAnimationRows.Create(this, actions, Letters),
				"How the digits move"),
			new ConfigTab("Widget", [new ConfigGroup(null, Properties(actions))],
				"The widget itself"),
		];
	}

	public override void Load(ConfigFile file)
	{
		base.Load(file);

		string section = Name;
		BoxTransparency = file.GetValue(section, "box_transparency", BoxTransparency).AsSingle();
		Style.Load(file, section, "text");
		Letters.Load(file, section);
	}

	public override void Save(ConfigFile file)
	{
		base.Save(file);

		string section = Name;
		file.SetValue(section, "box_transparency", BoxTransparency);
		Style.Save(file, section, "text");
		Letters.Save(file, section);
	}
}
