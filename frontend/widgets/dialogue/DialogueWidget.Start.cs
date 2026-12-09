using Godot;

// Starting a message: the one taken from the queue waits a moment for its avatar, so the
// first message of a run appears with it (issue #89).
public partial class DialogueWidget
{
	// The longest a message waits for its avatar, in seconds.
	public const double MaxAvatarWait = 1;

	// The message taken from the queue and waiting to start, or null. Out of the queue, so
	// a full queue can't drop it.
	private ChatMessage _held;
	private double _heldFor;

	public AvatarStyle Avatar { get; } = new();

	// The movement of the box as a message takes another's place.
	public AccentStyle Accent { get; } = new();

	// Whether the held message can start: its avatar is there or isn't coming, or it has
	// waited long enough. The box waits as well, so box and message appear together.
	private bool HeldReady => _held is not null
		&& (_heldFor >= MaxAvatarWait || !WaitsForAvatar(_held));

	private bool WaitsForAvatar(ChatMessage message) =>
		Avatar.Show && AvatarCache.Check(message.UserId, out _) == AvatarState.Loading;

	// With no message shown: takes the next from the queue and, once it is ready and there
	// is a box, shows it.
	private void StartNext(double delta)
	{
		if (_held is null)
		{
			if (!_queue.TryTake(out ChatMessage next))
				return;

			_held = next;
			_heldFor = 0;
		}

		if (!HeldReady)
		{
			_heldFor += delta;
			return;
		}

		// The box comes in this frame and the message starts in the next.
		if (_box is null)
			return;

		if (WaitsForAvatar(_held))
			_log.Debug("Message shown without waiting any longer for its avatar");

		Begin(_held);
		_held = null;
	}

	// Asks for the avatar of every message that will be shown. Only while drawn.
	private void RequestAvatars()
	{
		if (!Avatar.Show)
			return;

		foreach (ChatMessage message in _queue.Waiting)
			AvatarCache.Check(message.UserId, out _);
	}

	// The avatar goes in the card if it is there as the message starts, else the message
	// shows without one, also if it arrives later.
	private void AddAvatar(ChatCard card, ChatMessage message)
	{
		if (Avatar.Show && AvatarCache.Check(message.UserId, out Texture2D picture) == AvatarState.Ready)
			card.Accessory = new AvatarView(Avatar, picture);
	}

	// A made-up message with an avatar, a flat white square, to try the avatar settings.
	private void ReceiveTestWithAvatar() =>
		Receive(ChatTestMessage.Create() with { UserId = AvatarCache.TestUserId });
}
