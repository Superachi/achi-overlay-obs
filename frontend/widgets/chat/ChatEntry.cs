using Godot;

// One message's place in the list. It is not a container, so the card inside can be
// moved, scaled and faded without the list putting it back. It frees itself once its
// card has left.
public partial class ChatEntry : Control
{
	private readonly ChatCard _card;
	private readonly ChatCardMotion _motion;
	// Read as it is now, so a change reaches messages already on screen.
	private readonly ChatStyle _style;
	private double _age;

	// Godot needs a constructor without parameters.
	public ChatEntry() { }

	public ChatEntry(ChatMessage message, ChatStyle style)
	{
		_style = style;
		_card = new ChatCard(message, style);
		_motion = new ChatCardMotion(style);
		_card.AddChild(_motion);
		AddChild(_card);
		_card.MinimumSizeChanged += FitCard;
		Resized += FitCard;
	}

	public bool AlignRight
	{
		set => _card.AlignRight = value;
	}

	// It keeps its place in the list until it is gone.
	public bool IsLeaving { get; private set; }

	public override void _Process(double delta)
	{
		_age += delta;
		// Counted from when the message arrived. 0 is forever.
		if (_style.TimeToLive > 0 && _age >= _style.TimeToLive)
			Leave();
	}

	// As tall as the card. The width is whatever the list gives.
	public override Vector2 _GetMinimumSize()
	{
		return new Vector2(0, _card?.GetCombinedMinimumSize().Y ?? 0);
	}

	public void Leave()
	{
		if (IsLeaving)
			return;

		IsLeaving = true;
		_motion.Leave(() =>
		{
			// The list gives up the place at once; QueueFree waits for the frame's end.
			Visible = false;
			QueueFree();
		});
	}

	// A control grows to its minimum size by itself, but doesn't shrink back.
	private void FitCard()
	{
		_card.Size = new Vector2(Size.X, _card.GetCombinedMinimumSize().Y);
		UpdateMinimumSize();
	}
}
