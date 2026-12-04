using Godot;

// Shows chat messages in a box, newest at the bottom edge.
public partial class ChatWidget : BoxWidget
{
	// Behind the messages, as big as the widget.
	private readonly ColorRect _background = new()
	{
		MouseFilter = MouseFilterEnum.Ignore
	};

	// A container stacks its children, so we don't position messages ourselves.
	private readonly VBoxContainer _list = new() { ThemeTypeVariation = "ChatList" };

	// A message added this frame is not laid out yet.
	private bool _justAdded;

	// Sends test messages while TestInterval is above 0.
	private readonly Timer _testTimer = new();
	private double _testInterval;

	public const double MaxTestInterval = 10;

	protected override string Type => "chat";

	// Width is where text wraps. Beyond Height the oldest messages are removed.
	public ChatStyle Style { get; } = new();

	// Seconds between automatic test messages, or 0 for none. A testing aid: it is not
	// saved, so it is off again after a restart.
	public double TestInterval
	{
		get => _testInterval;
		set
		{
			_testInterval = value;
			ApplyTestInterval();
		}
	}

	// Text upside down would be unreadable.
	public override bool CanFlipVertically => false;

	// Where chat goes unless the layout file says otherwise.
	public ChatWidget() : base(395, 310)
	{
		Position = new Vector2(1511, 600);
		ZIndex = 10;
	}

	public override void _Ready()
	{
		Content.AddChild(_background);
		_background.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
		ShowBackground();

		AddChild(_testTimer);
		_testTimer.Timeout += () =>
		{
			if (!Deleted)
				SendTestMessage();
		};

		Content.AddChild(_list);
		// Pinned to the bottom edge, so the list grows upward.
		_list.SetAnchorsAndOffsetsPreset(LayoutPreset.BottomWide);
		_list.GrowVertical = GrowDirection.Begin;
	}

	// Checked every frame, because a message's height is only known after layout.
	public override void _Process(double delta)
	{
		// The newest message always stays, even if it's too tall by itself.
		while (_list.GetChildCount() > 1 && (_list.GetChildCount() > Style.MaxMessages || IsTooTall()))
			RemoveOldest();

		_justAdded = false;
		// Every frame, so previews, undo and redo are seen.
		ShowBackground();
	}

	public override ConfigTab[] ConfigTabs(WidgetActions actions) => ChatTabs.Create(this, actions);

	// Text is never mirrored: flipping aligns it to the right instead.
	protected override void ApplyFlip()
	{
		foreach (Node child in _list.GetChildren())
			((ChatEntry)child).AlignRight = FlipH;
	}

	private void ApplyTestInterval()
	{
		if (_testInterval <= 0)
			_testTimer.Stop();
		// Only when it changes, as starting begins the wait anew.
		else if (_testTimer.IsStopped() || _testTimer.WaitTime != _testInterval)
			_testTimer.Start(_testInterval);
	}

	// On the box only, so the messages keep their own looks.
	private void ShowBackground()
	{
		_background.Color = Style.BackgroundColor;
		float light = 1 - Style.BackgroundDim;
		_background.SelfModulate = new Color(light, light, light, 1 - Style.BackgroundTransparency);
	}

	private bool IsTooTall()
	{
		// Before layout the new text wraps after every letter, which is far too tall.
		return !_justAdded && _list.GetCombinedMinimumSize().Y > Height;
	}

	private void RemoveOldest()
	{
		Node oldest = _list.GetChild(0);
		// QueueFree only frees at the end of the frame, so take it out of the list now.
		_list.RemoveChild(oldest);
		oldest.QueueFree();
	}

	private void AddMessage(ChatMessage message)
	{
		_list.AddChild(new ChatEntry(message, Style) { AlignRight = FlipH });
		_justAdded = true;
	}

	public override void Load(ConfigFile file)
	{
		base.Load(file);

		Style.Load(file, Name);
	}

	public override void Save(ConfigFile file)
	{
		base.Save(file);

		Style.Save(file, Name);
	}

	// A made-up message, for this widget only.
	public void SendTestMessage()
	{
		AddMessage(ChatTestMessage.Create());
	}

	public void Listen(IChatSource source)
	{
		source.MessageReceived += AddMessage;
	}
}
