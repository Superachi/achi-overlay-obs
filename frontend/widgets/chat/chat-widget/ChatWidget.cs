using System.Linq;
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
	// False after a frame we were not drawn, whose heights can't be trusted.
	private bool _laidOut = true;

	// Sends test messages while TestInterval is above 0.
	private readonly Timer _testTimer = new();
	private double _testInterval;

	public const double MaxTestInterval = 10;

	public const string TypeId = "chat";
	protected override string Type => TypeId;

	// Width is where text wraps. Beyond Height the oldest messages are removed.
	public ChatStyle Style { get; } = new();

	public ChatSound Sound { get; } = new();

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
		_list.SortChildren += FollowLayout;
	}

	// Checked every frame, because a message's height is only known after layout.
	public override void _Process(double delta)
	{
		// A new message has no height yet, so room for it is only decided a frame later.
		bool decided = !_justAdded;
		MakeRoom();
		if (decided)
		{
			foreach (ChatEntry entry in _list.GetChildren().Cast<ChatEntry>())
				entry.Release();
		}

		_justAdded = false;
		_laidOut = Content.IsVisibleInTree();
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

	// For smooth scrolling.
	private void FollowLayout()
	{
		foreach (ChatEntry entry in _list.GetChildren().Cast<ChatEntry>())
		{
			if (entry.Visible)
				entry.Follow(_list.Position.Y + entry.Position.Y + entry.Size.Y - Content.Size.Y);
		}
	}

	// Cards that are leaving no longer count, though they are still in the list.
	private void MakeRoom()
	{
		// Oldest first.
		ChatEntry[] staying = _list.GetChildren().Cast<ChatEntry>()
			.Where(entry => !entry.IsLeaving)
			.ToArray();

		// The newest message always stays, even if it's too tall by itself.
		for (int oldest = 0; oldest < staying.Length - 1; oldest++)
		{
			if (staying.Length - oldest <= Style.MaxMessages && !IsTooTall())
				break;

			staying[oldest].Leave();
		}
	}

	private bool IsTooTall()
	{
		// Before layout the new text wraps after every letter, which is far too tall.
		// Nothing is laid out while we are not drawn, and until the frame after.
		if (_justAdded || !_laidOut)
			return false;

		// Added up here, as the list's own height includes the ones leaving.
		float[] heights = _list.GetChildren().Cast<ChatEntry>()
			.Where(entry => !entry.IsLeaving)
			.Select(entry => entry.GetCombinedMinimumSize().Y)
			.ToArray();
		int gap = _list.GetThemeConstant("separation");

		return heights.Sum() + gap * (heights.Length - 1) > Height;
	}

	private void AddMessage(ChatMessage message)
	{
		foreach (ChatEntry entry in _list.GetChildren().Cast<ChatEntry>())
			entry.Wait();

		ChatEntry added = null;
		added = new ChatEntry(message, Style, (from, to) => PlayLetterSounds(added, from, to))
			{ AlignRight = FlipH };
		_list.AddChild(added);
		_justAdded = true;

		// A deleted or hidden chat has to be silent.
		if (IsDrawn)
			Sound.PlayForMessage();
	}

	// Only the newest message is heard, so that several typing at once don't overlap.
	private void PlayLetterSounds(ChatEntry entry, int from, int to)
	{
		if (IsDrawn && _list.GetChild(-1) == entry)
			Sound.PlayForLetters(from, to);
	}

	public override void Load(ConfigFile file)
	{
		base.Load(file);

		Style.Load(file, Name);
		Sound.Load(file, Name);
	}

	public override void Save(ConfigFile file)
	{
		base.Save(file);

		Style.Save(file, Name);
		Sound.Save(file, Name);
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
