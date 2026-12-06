using Godot;

// The local time in a box, see-through black to start with.
public partial class ClockWidget : OverlayWidget
{
	private readonly CenteredText _time;
	private readonly ClockFormat _format = new();

	// How the time is written, as typed: see ClockFormat.
	public string TimeFormat { get; set; } = ClockFormat.Default;

	// How the time looks, and how its digits move.
	public TextStyle Style { get; } = new();
	public RectangleStyle Box { get; } = NewBox();
	public TextAnimation Letters { get; } = new();

	public const string TypeId = "clock";
	protected override string Type => TypeId;

	// Mirrored time would be unreadable.
	public override bool CanFlipHorizontally => false;
	public override bool CanFlipVertically => false;

	public ClockWidget()
	{
		Size = SmallestSize;
		_time = new CenteredText(Style, Letters);
		// Or the time is broken over two lines before the box has grown.
		_time.Label.AutowrapMode = TextServer.AutowrapMode.Off;
		_time.GrowHorizontal = GrowDirection.Both;
	}

	// What a new clock's box looks like, and reset gives.
	private static RectangleStyle NewBox() =>
		new(new SurfaceStyle { Color = Colors.Black, StartTransparency = 0.3f, Radius = 4 });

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

	// Only a different time builds the text again, so every frame is fine. Also for
	// the size, which follows the format and the style, as undo changes them too.
	private void ShowTime()
	{
		_time.Value = _format.Now(TimeFormat);
		FitText();
	}

	public override ConfigTab[] ConfigTabs(WidgetActions actions)
	{
		var format = new TextProperty("Time format", () => TimeFormat,
			text => actions.SetSetting(this, this, PropertyName.TimeFormat, text))
		{
			Tooltip = "How the time is written. HH is the hour out of 24 (14), hh out of 12 (02), " +
				"mm minutes, ss seconds, tt AM or PM. For example HH:mm:ss or hh:mm tt.",
		};

		return [
			new ConfigTab("Text", [
				new ConfigGroup(null, [format]),
				new ConfigGroup(null, TextStyleRows.Create(Style, (property, value, scrolled) =>
					actions.SetSetting(this, Style, property, value, scrolled))),
			], "How the time looks"),
			new ConfigTab("Animation", TextAnimationRows.Create(this, actions, Letters),
				"How the digits move"),
			new ConfigTab("Box", [
				new ConfigGroup(null, [
					RectangleWindow.Create(this, actions, Box, "Box",
						"Colour or texture, corners and mask of the box behind the time, in a window of its own.",
						NewBox()),
				]),
			], "The box behind the time"),
			new ConfigTab("Widget", [new ConfigGroup(null, Properties(actions))],
				"The widget itself"),
		];
	}

	public override void Load(ConfigFile file)
	{
		base.Load(file);

		string section = Name;
		TimeFormat = file.GetValue(section, "time_format", TimeFormat).AsString();
		Box.Load(file, section, "box");
		Style.Load(file, section, "text");
		Letters.Load(file, section);
	}

	public override void Save(ConfigFile file)
	{
		base.Save(file);

		string section = Name;
		file.SetValue(section, "time_format", TimeFormat);
		Box.Save(file, section, "box");
		Style.Save(file, section, "text");
		Letters.Save(file, section);
	}
}
