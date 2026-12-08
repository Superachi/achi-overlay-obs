using Godot;

// The title of another program's window, such as the song that is playing. Text only,
// as big as it needs. The title itself is never a setting, so it isn't saved.
// Spec: https://github.com/Superachi/achi-overlay-obs/issues/81
public partial class WindowTitleWidget : OverlayWidget
{
	// Shown until a window is picked.
	private const string Placeholder = "Window title";
	private const int DefaultTextSize = 32;

	private readonly IconText _row;
	private readonly WindowFollower _follower = new();

	public const string TypeId = "window_title";
	protected override string Type => TypeId;

	// Mirrored text would be unreadable.
	public override bool CanFlipHorizontally => false;
	public override bool CanFlipVertically => false;

	// The text has its own.
	public override bool HasTransparency => false;

	// How the title looks, and how its letters move.
	public TextStyle Style { get; } = new(DefaultTextSize);
	public TextAnimation Letters { get; } = new();

	// The process name of the program to follow, or empty for none.
	public string Program { get; set; } = "";

	// Phrases to take out of the title, one per line.
	public string FilterOut { get; set; } = "";

	// Whether the last title stays after its window closed. Only while we run.
	public bool KeepText { get; set; }

	public WindowTitleWidget()
	{
		_row = new IconText(Style, Letters) { ShowIcon = false, Text = Placeholder };
	}

	public override void _Ready()
	{
		Content.AddChild(_row);
		_row.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
		FitContent();
	}

	public override void _Process(double delta)
	{
		// Also while hidden, so it never switches to a window opened meanwhile. Nothing
		// is read for a deleted widget, and at once when it is brought back.
		if (!Deleted)
			_follower.Update(Program, delta);
		else
			_follower.ReadSoon();

		// Setting the text builds the label anew, so only when it differs.
		string wanted = Wanted();
		if (_row.Text != wanted)
			_row.Text = wanted;

		FitContent();
	}

	public override void Load(ConfigFile file)
	{
		base.Load(file);

		string section = Name;
		Program = file.GetValue(section, "program", Program).AsString();
		FilterOut = file.GetValue(section, "filter_out", FilterOut).AsString();
		KeepText = file.GetValue(section, "keep_text", KeepText).AsBool();
		Style.Load(file, section, "text");
		Letters.Load(file, section);
	}

	public override void Save(ConfigFile file)
	{
		base.Save(file);

		string section = Name;
		file.SetValue(section, "program", Program);
		file.SetValue(section, "filter_out", FilterOut);
		file.SetValue(section, "keep_text", KeepText);
		Style.Save(file, section, "text");
		Letters.Save(file, section);
	}

	private string Wanted()
	{
		if (Program == "")
			return Placeholder;

		return _follower.Found || KeepText
			? TitleFilter.Apply(_follower.LastTitle, FilterOut)
			: "";
	}

	// As big as the text needs, but never too small to click.
	private void FitContent()
	{
		_row.Refresh();
		Vector2 wanted = _row.GetCombinedMinimumSize().Max(Vector2.One * MinVisible);
		if (Size != wanted)
			FitTo(wanted);
	}
}
