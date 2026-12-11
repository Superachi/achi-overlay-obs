using System;
using System.Collections.Generic;
using Godot;

// Shows chat one message at a time in a box, as an RPG does its dialogue (issue #42).
// Messages wait their turn in a queue, which is not saved.
public partial class DialogueWidget : BoxWidget, IChatListener
{
	private static readonly Logger _log = Log.For("Chat");

	public const float DefaultTypewriterSpeed = 30;

	private readonly DialogueQueue<ChatMessage> _queue = new();
	private readonly ChatFeed _feed;
	// Null while there is no box on screen.
	private DialogueBox _box;
	// The message shown, or null with none to show.
	private ChatCard _card;
	private RemainingBadge _badge;
	// Messages shown since there was last nothing to show, the current one too.
	private int _inRun;
	// How long the shown message has been there, and how long it gets.
	private double _shownFor;
	private double _time;
	// The same for its whole text: how long it has been typed, and must be.
	private double _typedFor;
	private double _hold;

	public const string TypeId = "dialogue";
	protected override string Type => TypeId;

	// The looks and motions, as the chat has them. What is only about a list is not used.
	public ChatStyle Style { get; } = new() { Typewriter = { Speed = DefaultTypewriterSpeed } };

	public ChatSound Sound { get; } = new();

	public DialogueSettings Settings { get; } = new();

	public RemainingBadgeStyle Badge { get; } = new();

	public ChatTester Tester { get; }

	// Whether the box is there also without a message in it.
	private bool BoxStays => HeldReady || !Settings.HideWhenEmpty || EditMode.Editing;

	// Text upside down would be unreadable.
	public override bool CanFlipVertically => false;

	public DialogueWidget() : base(600, 150)
	{
		_feed = new ChatFeed(Receive);
		Tester = new ChatTester(this, Receive);
		ZIndex = 10;
	}

	public override void _Ready()
	{
		AddChild(Tester);
	}

	public override void _Process(double delta)
	{
		// Here too, as the setting can be lowered while messages wait.
		LogDropped(_queue.Trim(Settings.MaxQueue));
		// While hidden or deleted, messages wait.
		if (IsDrawn)
		{
			Advance(delta);
			RequestAvatars();
		}

		// A box that is leaving keeps the numbers it had.
		if (_card is not null)
		{
			CountRemaining();
			_card.PlaceAccessory((AccessorySide)Avatar.Side, Avatar.Spacing);
		}
		ShowBox();
	}

	public override void _ExitTree()
	{
		_feed.Stop();
	}

	// Ends the shown message once its time is up, and brings the next.
	private void Advance(double delta)
	{
		if (_card is not null)
		{
			_shownFor += delta;
			if (_card.IsTyped)
				_typedFor += delta;
			// A slow typewriter gets to finish, and leaves time to read what it typed.
			if (_shownFor >= _time && _typedFor >= _hold)
				End();
			return;
		}

		if (_box is not { IsLeaving: true })
			StartNext(delta);
	}

	// followsAnother: it takes the place of the message before it.
	private void Begin(ChatMessage message, bool followsAnother = false)
	{
		_badge = new RemainingBadge(Badge);
		_card = new ChatCard(message, Style, PlayLetterSounds) { AlignRight = FlipH, Badge = _badge };
		AddAvatar(_card, message);
		_inRun = followsAnother ? _inRun + 1 : 1;
		CountRemaining();
		_box.Hold(_card, followsAnother);
		_shownFor = 0;
		_time = DialogueTiming.Seconds(DialogueTiming.Letters(message), Settings.BaseTime,
			Settings.TimePerLetter, Settings.MinTime, Settings.MaxTime);
		_typedFor = 0;
		// Min time, or max where that is lower. A text shown at once has its time already.
		_hold = Style.Typewriter.Speed > 0 ? Math.Min(Settings.MinTime, _time) : 0;
		Sound.PlayForMessage(followsAnother);
	}

	private void CountRemaining() => _badge.Count(_queue.Count, _inRun + _queue.Count);

	private void End()
	{
		Sound.MessageEnded();
		// The next one takes its place at once, so the box is never empty in between.
		if (_queue.TryTake(out ChatMessage next))
		{
			Begin(next, followsAnother: true);
			return;
		}

		_card = null;
		// A box about to leave takes its message with it.
		if (BoxStays)
			_box.Hold(null);
		_log.Debug("Dialogue queue is empty");
	}

	// Brings the box in or takes it away, by whether there is anything to put in it.
	private void ShowBox()
	{
		bool wanted = _card is not null || BoxStays;
		if (wanted && _box is null)
		{
			_box = new DialogueBox(Style, Accent);
			Content.AddChild(_box);
		}
		else if (!wanted && _box is { IsLeaving: false })
		{
			DialogueBox leaving = _box;
			leaving.Leave(() =>
			{
				leaving.QueueFree();
				_box = null;
			});
		}
	}

	private void PlayLetterSounds(int from, int to)
	{
		// A deleted or hidden widget has to be silent.
		if (IsDrawn)
			Style.Typewriter.PlayForLetters(from, to);
	}

	private void Receive(ChatMessage message)
	{
		var dropped = _queue.Add(message, Settings.MaxQueue);
		_log.Debug("Dialogue queued a message from {User}, {Waiting} waiting",
			message.Username, _queue.Count);
		LogDropped(dropped);
	}

	private static void LogDropped(List<ChatMessage> dropped)
	{
		foreach (ChatMessage message in dropped)
			_log.Info("Dialogue queue is full: dropped the oldest message, from {User}",
				message.Username);
	}

	public void Listen(IChatSource source) => _feed.Listen(source);

	public override MenuEntry[] Menu(WidgetActions actions) =>
	[
		Tester.Entry(),
		new MenuEntry("Send test message with avatar", ReceiveTestWithAvatar, Icon: Icons.Load("bug")),
		.. base.Menu(actions),
	];

	public override ConfigTab[] ConfigTabs(WidgetActions actions) =>
		DialogueTabs.Create(this, actions);

	// Text is never mirrored: flipping aligns it to the right instead.
	protected override void ApplyFlip()
	{
		if (_card is not null)
			_card.AlignRight = FlipH;
	}

	public override void Load(ConfigFile file)
	{
		base.Load(file);

		Style.Load(file, Name);
		Sound.Load(file, Name);
		Settings.Load(file, Name);
		Badge.Load(file, Name);
		Avatar.Load(file, Name);
		Accent.Load(file, Name);
	}

	public override void Save(ConfigFile file)
	{
		base.Save(file);

		Style.Save(file, Name);
		Sound.Save(file, Name);
		Settings.Save(file, Name);
		Badge.Save(file, Name);
		Avatar.Save(file, Name);
		Accent.Save(file, Name);
	}
}
