using Godot;

// Shows the game's log lines in a box, newest at the bottom.
public partial class LogWidget : OverlayWidget
{
	private const int MaxLines = 100;

	private readonly RichTextLabel _text = new()
	{
		ScrollFollowing = true,
		VerticalAlignment = VerticalAlignment.Bottom,
		MouseFilter = MouseFilterEnum.Ignore
	};

	protected override string Type => "log";

	public float Width { get; set; } = 700;
	public float Height { get; set; } = 250;

	public override bool CanFlipVertically => false;

	public LogWidget()
	{
		Position = new Vector2(30, 60);
		ZIndex = 20;
	}

	public override void _Ready()
	{
		Size = new Vector2(Width, Height);

		// Looks defined in theme.tres.
		var background = new PanelContainer { ThemeTypeVariation = "LogPanel" };
		AddChild(background);
		background.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
		background.AddChild(_text);
		// We never scroll by hand, so the bar is only in the way.
		_text.GetVScrollBar().Modulate = Colors.Transparent;

		// Lines from before we existed, then every new one.
		foreach (LogLine line in Log.Recent)
			Add(line);

		Log.Added += Add;
	}

	public override void _ExitTree()
	{
		// Log outlives this node, so unsubscribe.
		Log.Added -= Add;
	}

	// Text is never mirrored: flipping aligns it to the right instead.
	protected override void ApplyFlip()
	{
		_text.HorizontalAlignment = FlipH ? HorizontalAlignment.Right : HorizontalAlignment.Left;
	}

	// AddText never reads BBCode, which matters: lines can contain viewers' chat.
	private void Add(LogLine line)
	{
		if (_text.GetParsedText().Length > 0)
			_text.Newline();

		_text.AddText(line.Text);

		while (_text.GetParagraphCount() > MaxLines)
			_text.RemoveParagraph(0);
	}

	public override void Load(ConfigFile file)
	{
		base.Load(file);

		string section = Name;
		Width = file.GetValue(section, "width", Width).AsSingle();
		Height = file.GetValue(section, "height", Height).AsSingle();
	}

	public override void Save(ConfigFile file)
	{
		base.Save(file);

		string section = Name;
		file.SetValue(section, "width", Width);
		file.SetValue(section, "height", Height);
	}
}
