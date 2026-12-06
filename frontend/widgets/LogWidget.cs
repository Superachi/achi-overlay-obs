using Godot;

// Shows the game's log lines in a box, newest at the bottom.
public partial class LogWidget : BoxWidget
{
	private const int MaxLines = 100;

	private readonly RichTextLabel _text = new()
	{
		ScrollFollowing = true,
		VerticalAlignment = VerticalAlignment.Bottom,
		MouseFilter = MouseFilterEnum.Ignore
	};

	public const string TypeId = "log";
	protected override string Type => TypeId;

	public override bool CanFlipVertically => false;

	public LogWidget() : base(700, 250)
	{
		Position = new Vector2(30, 60);
		ZIndex = 20;
	}

	public override void _Ready()
	{
		// Looks defined in theme.tres.
		var background = new PanelContainer { ThemeTypeVariation = "LogPanel" };
		Content.AddChild(background);
		background.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
		background.AddChild(_text);
		// We never scroll by hand, so the bar is only in the way.
		_text.GetVScrollBar().Modulate = Colors.Transparent;

		// Lines from before we existed, then every new one.
		foreach (LogLine line in Log.Recent)
			Add(line);

		Log.Added += OnAdded;
	}

	public override void _ExitTree()
	{
		// Log outlives this node, so unsubscribe.
		Log.Added -= OnAdded;
	}

	// Lines can come from other threads, but the label is only for the main one.
	private void OnAdded(LogLine line)
	{
		Callable.From(() =>
		{
			if (IsInstanceValid(this))
				Add(line);
		}).CallDeferred();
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
}
