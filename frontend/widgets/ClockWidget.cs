using Godot;

// The local time in a box, see-through black to start with.
public partial class ClockWidget : OverlayWidget
{
	private readonly CenteredText _time;

	// How the time looks, and how its digits move.
	public TextStyle Style { get; } = new();
	public SurfaceStyle Box { get; } = NewBox();
	public TextAnimation Letters { get; } = new();

	public const string TypeId = "clock";
	protected override string Type => TypeId;

	// Mirrored time would be unreadable.
	public override bool CanFlipHorizontally => false;
	public override bool CanFlipVertically => false;

	public ClockWidget()
	{
		Size = new Vector2(200, 80);
		_time = new CenteredText(Style, Letters);
		// Or a big size breaks the time over two lines: it sticks out on both sides instead.
		_time.Label.AutowrapMode = TextServer.AutowrapMode.Off;
		_time.GrowHorizontal = GrowDirection.Both;
	}

	// What a new clock's box looks like, and reset gives.
	private static SurfaceStyle NewBox() =>
		new() { Color = Colors.Black, StartTransparency = 0.3f, Radius = 4 };

	// The box and the text each have their own, instead of one for the widget.
	public override bool HasTransparency => false;

	public override void _Ready()
	{
		var box = new Surface(Box);
		Content.AddChild(box);
		box.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);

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
			new ConfigTab("Box", [
				new ConfigGroup(null, SurfaceRows.Create(this, actions, Box, defaults: NewBox())),
			], "The box behind the time"),
			new ConfigTab("Widget", [new ConfigGroup(null, Properties(actions))],
				"The widget itself"),
		];
	}

	public override void Load(ConfigFile file)
	{
		base.Load(file);

		string section = Name;
		Box.Load(file, section, "box");
		Style.Load(file, section, "text");
		Letters.Load(file, section);
	}

	public override void Save(ConfigFile file)
	{
		base.Save(file);

		string section = Name;
		Box.Save(file, section, "box");
		Style.Save(file, section, "text");
		Letters.Save(file, section);
	}
}
