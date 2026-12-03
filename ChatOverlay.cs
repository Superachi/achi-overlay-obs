using Godot;

// Shows each chat message on screen, newest at the bottom.
public partial class ChatOverlay : Node2D
{
	private const string VisualScenePath = "res://ChatMessageVisual.tscn";

	// A container stacks its children, so we don't position messages ourselves.
	private readonly VBoxContainer _list = new();
	private PackedScene _visualScene;

	public override void _Ready()
	{
		_visualScene = GD.Load<PackedScene>(VisualScenePath);
		AddChild(_list);
	}

	// Chat text comes from viewers, so it must not be read as BBCode.
	// "[lb]" is the BBCode for a literal "[".
	private static string EscapeBbcode(string text)
	{
		return text.Replace("[", "[lb]");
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
