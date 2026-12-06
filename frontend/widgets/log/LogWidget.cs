using Godot;

// Shows the game's log lines in a box, newest at the bottom. Outside edit mode the
// mouse scrolls, selects and copies, and Ctrl+F over it opens a search bar.
// See LogView for the lines, LogSearchBar for the search and LogQuery for what it matches.
public partial class LogWidget : BoxWidget
{
	private readonly LogView _view = new();
	private readonly LogSearchBar _bar = new();
	private bool _searchAlways;
	// What the text was last styled for, to notice undo and redo.
	private int _styledFor;
	private bool _wasEditing;

	public const string TypeId = "log";
	protected override string Type => TypeId;

	public override bool CanFlipVertically => false;

	// The mouse is for scrolling and selecting, outside edit mode.
	protected override bool TakesMouse => true;

	// The font, size, colour and outline of the lines. A new one looks as the log always did.
	public TextStyle Style { get; } = NewStyle();

	// Which parts of each line show, and the colours of the levels.
	public LogLook Look { get; } = new();

	// Whether the search bar stays visible, instead of appearing with Ctrl+F.
	public bool SearchAlways
	{
		get => _searchAlways;
		set
		{
			_searchAlways = value;
			_bar.Always = value;
		}
	}

	public LogWidget() : base(700, 250)
	{
		Position = new Vector2(30, 60);
		ZIndex = 20;
	}

	// What a new log's text looks like, and what reset gives.
	private static TextStyle NewStyle() => new(16) { Colour = new Color(0.875f, 0.875f, 0.875f) };

	// Subscribed before _Ready reads Log.Recent, so no line falls in between.
	public override void _EnterTree()
	{
		base._EnterTree();
		Log.Added += OnAdded;
	}

	public override void _Ready()
	{
		// Looks defined in theme.tres. It lets the mouse through to the text.
		var background = new PanelContainer
		{
			ThemeTypeVariation = "LogPanel",
			MouseFilter = MouseFilterEnum.Ignore
		};
		Content.AddChild(background);
		background.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);

		var rows = new VBoxContainer();
		rows.AddThemeConstantOverride("separation", 4);
		background.AddChild(rows);
		rows.AddChild(_bar);
		rows.AddChild(_view);

		_bar.Changed += text => _view.SetQuery(LogQuery.Parse(text));
		_view.ApplyStyle(Style, Look);
		_styledFor = StyleSignature();

		// Lines from before we existed, then every new one.
		_view.Load(Log.Recent);

		// After the lines that arrived meanwhile, which Load may already have.
		Callable.From(_view.EndLoad).CallDeferred();
	}

	public override void _ExitTree()
	{
		// Log outlives this node, so unsubscribe.
		Log.Added -= OnAdded;
	}

	public override void _Process(double delta)
	{
		// Undo and redo change the style without telling us.
		if (_styledFor != StyleSignature())
		{
			_view.ApplyStyle(Style, Look);
			_styledFor = StyleSignature();
		}

		// Edit mode takes the mouse and the keys, so the search ends there.
		if (EditMode.Editing && !_wasEditing)
			_bar.Close();

		_wasEditing = EditMode.Editing;
	}

	private int StyleSignature() => System.HashCode.Combine(Style.Signature(), Look.Signature());

	// Ctrl+F while the mouse is over the widget.
	public override void _UnhandledKeyInput(InputEvent @event)
	{
		if (@event is not InputEventKey { Pressed: true, Echo: false, CtrlPressed: true, Keycode: Key.F })
			return;

		if (EditMode.Editing || !IsVisibleInTree() || !Bounds.HasPoint(GetGlobalMousePosition()))
			return;

		_bar.Open();
		GetViewport().SetInputAsHandled();
	}

	// Lines can come from other threads, but the label is only for the main one.
	private void OnAdded(LogLine line)
	{
		Callable.From(() =>
		{
			if (IsInstanceValid(this))
				_view.Add(line);
		}).CallDeferred();
	}

	// Text is never mirrored: flipping aligns it to the right instead.
	protected override void ApplyFlip()
	{
		_view.HorizontalAlignment = FlipH ? HorizontalAlignment.Right : HorizontalAlignment.Left;
	}

	public override ConfigTab[] ConfigTabs(WidgetActions actions)
	{
		var search = new ToggleProperty("Always show search bar", () => SearchAlways,
			on => actions.SetSetting(this, this, PropertyName.SearchAlways, on), false)
		{
			Tooltip = "Keeps the search bar visible. Otherwise it appears with Ctrl+F while " +
				"the mouse is over the log, outside edit mode.",
		};

		return [
			new ConfigTab("Text", [
				new ConfigGroup(null, TextStyleRows.Create(Style, (property, value, scrolled) =>
					actions.SetSetting(this, Style, property, value, scrolled),
					options: new TextStyleRowOptions(Defaults: NewStyle(), Colour: false))),
			], "How the lines look; their colours are on the Lines tab"),
			new ConfigTab("Lines", LogLookRows.Create(Look, (property, value) =>
				actions.SetSetting(this, Look, property, value)), "What each line shows"),
			new ConfigTab("Widget", [new ConfigGroup(null, [search, .. Properties(actions)])],
				"The widget itself"),
		];
	}

	public override void Load(ConfigFile file)
	{
		base.Load(file);

		string section = Name;
		SearchAlways = file.GetValue(section, "search_always", SearchAlways).AsBool();
		Style.Load(file, section, "text");
		Look.Load(file, section, "look");
	}

	public override void Save(ConfigFile file)
	{
		base.Save(file);

		string section = Name;
		file.SetValue(section, "search_always", SearchAlways);
		Style.Save(file, section, "text");
		Look.Save(file, section, "look");
	}
}
