using Godot;

// Shows chat messages in a box, newest at the bottom edge.
public partial class ChatWidget : BoxWidget
{
	private const string VisualScenePath = "res://ChatMessageVisual.tscn";

	// A container stacks its children, so we don't position messages ourselves.
	private readonly VBoxContainer _list = new();
	private PackedScene _visualScene;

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
		_visualScene = GD.Load<PackedScene>(VisualScenePath);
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
	}

	// Width and the rest, then the channel.
	public override WidgetProperty[] Properties(WidgetActions actions)
	{
		return [.. base.Properties(actions), actions.ChannelProperty()];
	}

	public override ConfigTab[] ConfigTabs(WidgetActions actions) => ChatDummyTabs.Create();

	// Messages already there wrap at the new width.
	protected override void OnResized()
	{
		foreach (Node child in _list.GetChildren())
			((ChatMessageVisual)child).MaxWidth = Width;
	}

	// Text is never mirrored: flipping aligns it to the right instead.
	protected override void ApplyFlip()
	{
		foreach (Node child in _list.GetChildren())
			((ChatMessageVisual)child).AlignRight = FlipH;
	}

	// Chat text comes from viewers, so it must not be read as BBCode.
	// "[lb]" is the BBCode for a literal "[".
	private static string EscapeBbcode(string text)
	{
		return text.Replace("[", "[lb]");
	}

	private bool IsTooTall()
	{
		return _list.GetCombinedMinimumSize().Y > Height;
	}

	private void RemoveOldest()
	{
		var oldest = _list.GetChild<ChatMessageVisual>(0);
		// Delete only frees at the end of the frame, so take it out of the list now.
		_list.RemoveChild(oldest);
		oldest.Delete();
	}

	private void AddMessage(ChatMessage message)
	{
		var visual = _visualScene.Instantiate<ChatMessageVisual>();
		visual.MaxWidth = Width;
		visual.AlignRight = FlipH;
		visual.SetMessage($"[b]{EscapeBbcode(message.Username)}[/b]: {EscapeBbcode(message.Text)}");
		_list.AddChild(visual);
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
