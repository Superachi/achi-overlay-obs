using Godot;

// A sample text to try the looping letter animations on.
public partial class LetterTestWidget : BoxWidget
{
	public const string DefaultText = "Hello, chat!";

	private readonly StyledLabel _label;
	private string _sampleText = DefaultText;

	public const string TypeId = "test_letters";
	protected override string Type => TypeId;

	// Mirrored text would be unreadable.
	public override bool CanFlipHorizontally => false;
	public override bool CanFlipVertically => false;

	// The text has its own.
	public override bool HasTransparency => false;

	public TextAnimation Letters { get; } = new();

	public string SampleText
	{
		get => _sampleText;
		set { _sampleText = value; _label.Value = value; }
	}

	public LetterTestWidget() : base(600, 150)
	{
		// An outline, as it is drawn apart from the letter, so rotation and scale show if
		// the two stay together.
		var style = new TextStyle(56) { Outline = true, OutlineThickness = 8 };
		_label = new StyledLabel(style, Letters)
		{
			Value = _sampleText,
			FitContent = true,
			HorizontalAlignment = HorizontalAlignment.Center,
		};
	}

	public override void _Ready()
	{
		// Keeps the text in the middle of the box.
		var middle = new CenterContainer { MouseFilter = MouseFilterEnum.Ignore };
		Content.AddChild(middle);
		middle.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
		middle.AddChild(_label);
		OnResized();
	}

	protected override void OnResized()
	{
		_label.CustomMinimumSize = new Vector2(Width, 0);
	}

	public override ConfigTab[] ConfigTabs(WidgetActions actions)
	{
		return [
			new ConfigTab("Letters", [
				new ConfigGroup(null, [
					new TextProperty("Sample text", () => SampleText,
						text => actions.SetSetting(this, this, PropertyName.SampleText, text))
					{
						Tooltip = "The text the animations are tried on.",
					},
				]),
				.. TextAnimationRows.Create(this, actions, Letters),
			], "The text and its animations"),
			new ConfigTab("Widget", [new ConfigGroup(null, Properties(actions))],
				"The box itself"),
		];
	}

	public override void Load(ConfigFile file)
	{
		base.Load(file);

		string section = Name;
		SampleText = file.GetValue(section, "text", SampleText).AsString();
		Letters.Load(file, section);
	}

	public override void Save(ConfigFile file)
	{
		base.Save(file);

		string section = Name;
		file.SetValue(section, "text", SampleText);
		Letters.Save(file, section);
	}
}
