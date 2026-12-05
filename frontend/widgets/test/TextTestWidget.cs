using Godot;

// Sample text to try the shared TextStyle on. Not a real widget: it is in the
// Add widget > Test menu.
public partial class TextTestWidget : BoxWidget
{
	private const string DefaultText = "The quick brown fox";

	private readonly StyledLabel _label;

	public const string TypeId = "test_text";
	protected override string Type => TypeId;

	// Mirrored text would be unreadable.
	public override bool CanFlipHorizontally => false;
	public override bool CanFlipVertically => false;

	// The text has its own.
	public override bool HasTransparency => false;

	public TextStyle Style { get; } = new();

	// The sample text.
	public string Sample { get; set; } = DefaultText;

	// A HorizontalAlignment: left, centre or right.
	public int Alignment { get; set; }

	public TextTestWidget() : base(500, 200)
	{
		_label = new StyledLabel(Style) { Value = Sample };
	}

	public override void _Ready()
	{
		Content.AddChild(_label);
		_label.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
	}

	// Undo and redo change the text and alignment without telling us.
	public override void _Process(double delta)
	{
		if (_label.Value != Sample)
			_label.Value = Sample;
		_label.HorizontalAlignment = (HorizontalAlignment)Alignment;
	}

	public override ConfigTab[] ConfigTabs(WidgetActions actions)
	{
		WidgetProperty[] text = [
			new TextProperty("Sample text", () => Sample,
				value => actions.SetSetting(this, this, PropertyName.Sample, value), Multiline: true)
			{
				Tooltip = "The text to try the style on.",
			},
			new ChoiceProperty("Alignment", ["Left", "Center", "Right"], () => Alignment,
				value => actions.SetSetting(this, this, PropertyName.Alignment, value), Reset: 0)
			{
				Tooltip = "Which side of the box the text lines up with.",
			},
			.. TextStyleRows.Create(Style, (property, value, scrolled) =>
				actions.SetSetting(this, Style, property, value, scrolled)),
		];

		return [
			new ConfigTab("Text", [new ConfigGroup(null, text)], "The text and how it looks"),
			new ConfigTab("Widget", [new ConfigGroup(null, Properties(actions))],
				"The widget itself"),
		];
	}

	public override void Load(ConfigFile file)
	{
		base.Load(file);

		string section = Name;
		Sample = file.GetValue(section, "sample", Sample).AsString();
		Alignment = file.GetValue(section, "alignment", Alignment).AsInt32();
		Style.Load(file, section, "text");
	}

	public override void Save(ConfigFile file)
	{
		base.Save(file);

		string section = Name;
		file.SetValue(section, "sample", Sample);
		file.SetValue(section, "alignment", Alignment);
		Style.Save(file, section, "text");
	}
}
