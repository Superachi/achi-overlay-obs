using Godot;

// Shows chat messages in a box, newest at the bottom edge.
public partial class ChatWidget : BoxWidget
{
	// A container stacks its children, so we don't position messages ourselves.
	private readonly VBoxContainer _list = new() { ThemeTypeVariation = "ChatList" };

	// A message added this frame is not laid out yet.
	private bool _justAdded;

	protected override string Type => "chat";

	// Width is where text wraps. Beyond Height the oldest messages are removed.
	public int MaxMessages { get; set; } = 20;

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
		Content.AddChild(_list);
		// Pinned to the bottom edge, so the list grows upward.
		_list.SetAnchorsAndOffsetsPreset(LayoutPreset.BottomWide);
		_list.GrowVertical = GrowDirection.Begin;
	}

	// Checked every frame, because a message's height is only known after layout.
	public override void _Process(double delta)
	{
		// The newest message always stays, even if it's too tall by itself.
		while (_list.GetChildCount() > 1 && (_list.GetChildCount() > MaxMessages || IsTooTall()))
			RemoveOldest();

		_justAdded = false;
	}

	// Width and the rest, then the channel.
	public override WidgetProperty[] Properties(WidgetActions actions)
	{
		return [.. base.Properties(actions), actions.ChannelProperty()];
	}

	public override ConfigTab[] ConfigTabs(WidgetActions actions) =>
		ChatDummyTabs.Create(() => AddMessage(ChatTestMessage.Create()));

	// Text is never mirrored: flipping aligns it to the right instead.
	protected override void ApplyFlip()
	{
		foreach (Node child in _list.GetChildren())
			((ChatEntry)child).AlignRight = FlipH;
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
		_list.AddChild(new ChatEntry(message) { AlignRight = FlipH });
		_justAdded = true;
	}

	public override void Load(ConfigFile file)
	{
		base.Load(file);

		string section = Name;
		MaxMessages = file.GetValue(section, "max_messages", MaxMessages).AsInt32();
	}

	public override void Save(ConfigFile file)
	{
		base.Save(file);

		string section = Name;
		file.SetValue(section, "max_messages", MaxMessages);
	}

	public void Listen(IChatSource source)
	{
		source.MessageReceived += AddMessage;
	}
}
