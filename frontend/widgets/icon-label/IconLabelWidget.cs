using Godot;

// An image next to a line of text, for socials and the like. The image can be left out,
// leaving a plain label. The widget is as big as both need.
// Spec: https://github.com/Superachi/achi-overlay-obs/issues/16
public partial class IconLabelWidget : OverlayWidget
{
	private const int MinIconSize = 8;
	private const int MaxIconSize = 1080;
	private const int DefaultIconSize = 64;
	private const int MaxSpacing = 200;
	private const int DefaultSpacing = 12;
	private const int DefaultTextSize = 32;
	private const string DefaultText = "Label";

	private readonly IconText _row;

	public const string TypeId = "icon_label";
	protected override string Type => TypeId;

	// Mirrored text would be unreadable.
	public override bool CanFlipHorizontally => false;
	public override bool CanFlipVertically => false;

	// The text has its own.
	public override bool HasTransparency => false;

	public TextStyle Style { get; } = new(DefaultTextSize);

	public string Text
	{
		get => _row.Text;
		set => _row.Text = value;
	}

	public bool ShowIcon
	{
		get => _row.ShowIcon;
		set => _row.ShowIcon = value;
	}

	// A plain file name in ImageContent.Folder, or empty for none.
	public string IconFile
	{
		get => _row.Icon.File;
		set { _row.Icon.File = value; _row.Refresh(); }
	}

	public int IconSize
	{
		get => (int)_row.Icon.LongestSide;
		set => _row.Icon.LongestSide = Mathf.Clamp(value, MinIconSize, MaxIconSize);
	}

	// An IconSide, as a number for the setting and the layout file.
	public int IconPosition
	{
		get => (int)_row.Side;
		set => _row.Side = (IconSide)Mathf.Clamp(value, (int)IconSide.Left, (int)IconSide.Below);
	}

	public int Spacing
	{
		get => _row.Spacing;
		set => _row.Spacing = Mathf.Clamp(value, 0, MaxSpacing);
	}

	public IconLabelWidget()
	{
		_row = new IconText(Style) { Text = DefaultText, Spacing = DefaultSpacing };
	}

	public override void _Ready()
	{
		Content.AddChild(_row);
		_row.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
		FitContent();
	}

	// The size follows the settings, which undo and redo change too.
	public override void _Process(double delta)
	{
		_row.Icon.ShownScale = Scale.X;
		FitContent();
	}

	public override void Load(ConfigFile file)
	{
		base.Load(file);

		string section = Name;
		ShowIcon = file.GetValue(section, "show_icon", ShowIcon).AsBool();
		// The size first, so that an SVG is rasterised once.
		IconSize = file.GetValue(section, "icon_size", IconSize).AsInt32();
		_row.Icon.ShownScale = Scale.X;
		IconFile = file.GetValue(section, "icon_image", IconFile).AsString();
		IconPosition = file.GetValue(section, "icon_position", IconPosition).AsInt32();
		Spacing = file.GetValue(section, "spacing", Spacing).AsInt32();
		Text = file.GetValue(section, "text", Text).AsString();
		Style.Load(file, section, "text");
	}

	public override void Save(ConfigFile file)
	{
		base.Save(file);

		string section = Name;
		file.SetValue(section, "show_icon", ShowIcon);
		file.SetValue(section, "icon_size", IconSize);
		// "*_image" is a key LayoutCleanup knows, or the copy would be removed as unused.
		file.SetValue(section, "icon_image", IconFile);
		file.SetValue(section, "icon_position", IconPosition);
		file.SetValue(section, "spacing", Spacing);
		file.SetValue(section, "text", Text);
		Style.Save(file, section, "text");
	}

	// As big as the icon and text need, but never too small to click.
	private void FitContent()
	{
		_row.Refresh();
		Vector2 wanted = _row.GetCombinedMinimumSize().Max(Vector2.One * MinVisible);
		if (Size == wanted)
			return;

		Size = wanted;
		// Shrinking must not take a widget that hangs off the screen out of reach.
		if (IsInsideTree())
			Position = KeepOnScreen(Position);
	}
}
