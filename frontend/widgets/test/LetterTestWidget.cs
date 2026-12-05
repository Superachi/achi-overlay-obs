using Godot;

// A sample text to try the looping letter animations on.
public partial class LetterTestWidget : BoxWidget
{
	public const string DefaultText = "Hello, chat!";
	private const int FontSize = 56;

	private readonly StyledLabel _label;
	private string _sampleText = DefaultText;

	protected override string Type => "test_letters";

	// Mirrored text would be unreadable.
	public override bool CanFlipHorizontally => false;
	public override bool CanFlipVertically => false;

	public TextAnimation Letters { get; } = new();

	public string SampleText
	{
		get => _sampleText;
		set { _sampleText = value; _label.SetLabelText(value); }
	}

	public LetterTestWidget() : base(600, 150)
	{
		_label = new StyledLabel(Letters);
		_label.AddThemeFontSizeOverride("normal_font_size", FontSize);
		_label.AddThemeColorOverride("default_color", Colors.White);
		// An outline, as it is drawn apart from the letter, so rotation and scale show if
		// the two stay together.
		_label.AddThemeConstantOverride("outline_size", 8);
		_label.AddThemeColorOverride("font_outline_color", Colors.Black);
		_label.SetLabelText(_sampleText);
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
