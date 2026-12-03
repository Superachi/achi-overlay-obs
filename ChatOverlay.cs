using Godot;

// Shows each chat message on screen, newest at the bottom.
public partial class ChatOverlay : Node2D
{
	private const string VisualScenePath = "res://ChatMessageVisual.tscn";

	// A container stacks its children, so we don't position messages ourselves.
	private readonly VBoxContainer _list = new();
	private PackedScene _visualScene;

	public int MaxMessages { get; init; } = 20;

	public override void _Ready()
	{
		_visualScene = GD.Load<PackedScene>(VisualScenePath);
		AddChild(_list);
	}

	// Checked every frame, because a message's height is only known after layout.
	public override void _Process(double delta)
	{
		// The newest message always stays, even if it's too tall by itself.
		while (_list.GetChildCount() > 1 && (_list.GetChildCount() > MaxMessages || IsTooTall()))
			RemoveOldest();
	}

	// Chat text comes from viewers, so it must not be read as BBCode.
	// "[lb]" is the BBCode for a literal "[".
	private static string EscapeBbcode(string text)
	{
		return text.Replace("[", "[lb]");
	}

	// True if the messages reach below the bottom of the window.
	private bool IsTooTall()
	{
		float availableHeight = GetViewportRect().Size.Y - GlobalPosition.Y;
		return _list.GetCombinedMinimumSize().Y > availableHeight;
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
		visual.SetMessage($"[b]{EscapeBbcode(message.Username)}[/b]: {EscapeBbcode(message.Text)}");
		_list.AddChild(visual);
	}

	public void Listen(IChatSource source)
	{
		source.MessageReceived += AddMessage;
	}
}
