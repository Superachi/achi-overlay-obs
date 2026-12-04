using Godot;

// One message's place in the list. It is not a container, so the card inside can be
// moved, scaled and faded without the list putting it back.
public partial class ChatEntry : Control
{
	private readonly ChatCard _card;

	// Godot needs a constructor without parameters.
	public ChatEntry() { }

	public ChatEntry(ChatMessage message, ChatStyle style)
	{
		_card = new ChatCard(message, style);
		_card.AddChild(new ChatCardMotion(style));
		AddChild(_card);
		_card.MinimumSizeChanged += FitCard;
		Resized += FitCard;
	}

	public bool AlignRight
	{
		set => _card.AlignRight = value;
	}

	// As tall as the card. The width is whatever the list gives.
	public override Vector2 _GetMinimumSize()
	{
		return new Vector2(0, _card?.GetCombinedMinimumSize().Y ?? 0);
	}

	// A control grows to its minimum size by itself, but doesn't shrink back.
	private void FitCard()
	{
		_card.Size = new Vector2(Size.X, _card.GetCombinedMinimumSize().Y);
		UpdateMinimumSize();
	}
}
