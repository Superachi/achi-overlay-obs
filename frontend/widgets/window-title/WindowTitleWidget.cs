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
	private readonly MotionSwap _swap;
	private readonly WindowFollower _follower = new();
	// Whether the text was in sight the last time it was set. Not before the first time.
	private bool _wasDrawn;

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

	// How a title comes in, and how the one before it leaves.
	public Motion Enter { get; } = new("enter");
	public Motion Exit { get; } = new("exit");

	// The process name of the program to follow, or empty for none.
	public string Program { get; set; } = "";

	// Phrases to take out of the title, one per line.
	public string FilterOut { get; set; } = "";

	// Whether the last title stays after its window closed. Only while we run.
	public bool KeepText { get; set; }

	public WindowTitleWidget()
	{
		_row = new IconText(Style, Letters) { ShowIcon = false, Text = Placeholder };
		_swap = new MotionSwap(Enter, Exit, Placeholder, text =>
		{
			_row.Text = text;
			FitContent();
		});
	}

	public override void _Ready()
	{
		Content.AddChild(_swap);
		_swap.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
		_swap.AddChild(_row);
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

		// Hiding takes a moment: the title is left as it is until it is out of sight, or
		// it would jump. The first text, and what changed out of sight, is just shown.
		if (IsDrawn || !Content.Visible)
		{
			_swap.Set(Wanted(), IsDrawn && _wasDrawn);
			_wasDrawn = IsDrawn;
		}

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
		Enter.Load(file, section);
		Exit.Load(file, section);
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
		Enter.Save(file, section);
		Exit.Save(file, section);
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
