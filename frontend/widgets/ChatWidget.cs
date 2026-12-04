using Godot;

// Shows chat messages in a box, newest at the bottom edge.
public partial class ChatWidget : OverlayWidget
{
	private const string VisualScenePath = "res://ChatMessageVisual.tscn";

	// A container stacks its children, so we don't position messages ourselves.
	private readonly VBoxContainer _list = new();
	private PackedScene _visualScene;

	protected override string Type => "chat";

	// Where text wraps.
	public float Width { get; set; } = 395;
	// Oldest messages are removed beyond this.
	public float Height { get; set; } = 310;
	public int MaxMessages { get; set; } = 20;

	// Text upside down would be unreadable.
	public override bool CanFlipVertically => false;

	// Where chat goes unless the layout file says otherwise.
	public ChatWidget()
	{
		Position = new Vector2(1511, 600);
		ZIndex = 10;
	}

	public override void _Ready()
	{
		_visualScene = GD.Load<PackedScene>(VisualScenePath);
		Size = new Vector2(Width, Height);

		AddChild(_list);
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
		Width = file.GetValue(section, "width", Width).AsSingle();
		Height = file.GetValue(section, "height", Height).AsSingle();
		MaxMessages = file.GetValue(section, "max_messages", MaxMessages).AsInt32();
	}

	public override void Save(ConfigFile file)
	{
		base.Save(file);

		string section = Name;
		file.SetValue(section, "width", Width);
		file.SetValue(section, "height", Height);
		file.SetValue(section, "max_messages", MaxMessages);
	}

	public void Listen(IChatSource source)
	{
		source.MessageReceived += AddMessage;
	}
}
