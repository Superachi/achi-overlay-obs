using System;
using Godot;

// One message's place in the list. It is not a container, so the card inside can be
// moved, scaled and faded without the list putting it back. It frees itself once its
// card has left.
public partial class ChatEntry : Control
{
	private const float ScrollSpeed = 15;

	// Holds the card away from its place while it glides there. The card's own position
	// is for entering and leaving.
	private readonly Control _holder = new() { MouseFilter = MouseFilterEnum.Ignore };
	// How far below or above its place the card still is.
	private readonly SmoothValue _scroll = new(ScrollSpeed);
	// Where the place was, or null before the first layout.
	private float? _bottom;
	// With leaving cards staying put, nothing moves on screen after a new message until the
	// chat knows which cards have to leave for it. That takes a frame or two.
	private bool _waiting;
	// Not shown yet, as the others haven't made way.
	private bool _arriving = true;
	private readonly ChatCard _card;
	private readonly ChatCardMotion _motion;
	// Read as it is now, so a change reaches messages already on screen.
	private readonly ChatStyle _style;
	private double _age;

	// Godot needs a constructor without parameters.
	public ChatEntry() { }

	// lettersTyped is told as the typewriter gets to letters, until we leave.
	public ChatEntry(ChatMessage message, ChatStyle style, Action<int, int> lettersTyped)
	{
		_style = style;
		_card = new ChatCard(message, style, (from, to) =>
		{
			if (!IsLeaving)
				lettersTyped(from, to);
		});
		_motion = new ChatCardMotion(style);
		_card.AddChild(_motion);
		AddChild(_holder);
		_holder.AddChild(_card);
		_card.MinimumSizeChanged += FitCard;
		Resized += FitCard;
	}

	public bool AlignRight
	{
		set => _card.AlignRight = value;
	}

	// It keeps its place in the list until it is gone.
	public bool IsLeaving { get; private set; }

	// Whether it is held where it is drawn instead of moving with the others.
	private bool StaysPut => IsLeaving && _style.LeavingStaysPut;

	public override void _Ready()
	{
		Wait();
		if (_waiting)
			_holder.Modulate = Colors.Transparent;
	}

	public override void _Process(double delta)
	{
		_age += delta;
		// Counted from when the message arrived. 0 is forever.
		if (_style.TimeToLive > 0 && _age >= _style.TimeToLive)
			Leave();

		if (!_waiting)
			ShowScroll(_scroll.Update(delta));
	}

	// As tall as the card. The width is whatever the list gives.
	public override Vector2 _GetMinimumSize()
	{
		return new Vector2(0, _card?.GetCombinedMinimumSize().Y ?? 0);
	}

	// Told after every layout where this entry's bottom edge is, measured from the bottom
	// of the chat. That edge only moves when messages below it come or go.
	public void Follow(float bottom)
	{
		// Several layouts in one frame add up, so passing ones cancel out.
		// A new message is simply in its place while its first layout settles.
		if ((StaysPut || _waiting || _style.SmoothScrolling) && _age > 0 && _bottom is float old)
			_scroll.Jump(_scroll.Current + old - bottom);
		else
			_scroll.Jump(0);

		// Back to its place, unless held: then there is nowhere to go.
		if (!StaysPut)
			_scroll.Target = 0;
		_bottom = bottom;
		// At once, so the card is never drawn in the new place first.
		ShowScroll(_scroll.Current);
	}

	// Told when a new message is added.
	public void Wait()
	{
		if (_style.LeavingStaysPut && !IsLeaving)
			_waiting = true;
	}

	// Told once the chat knows which cards have to leave.
	public void Release()
	{
		// A new card is simply in its place. So are the others without smooth scrolling.
		if (_arriving || (_waiting && !StaysPut && !_style.SmoothScrolling))
		{
			_scroll.Jump(0);
			ShowScroll(0);
		}

		_arriving = false;
		_waiting = false;
		_holder.Modulate = Colors.White;
	}

	public void Leave()
	{
		if (IsLeaving)
			return;

		IsLeaving = true;
		// Stops a glide where it is.
		if (StaysPut)
			_scroll.Jump(_scroll.Current);
		_motion.Leave(() =>
		{
			// The list gives up the place at once; QueueFree waits for the frame's end.
			Visible = false;
			QueueFree();
		});
	}

	private void ShowScroll(float offset)
	{
		_holder.Position = new Vector2(0, offset);
	}

	// A control grows to its minimum size by itself, but doesn't shrink back.
	private void FitCard()
	{
		_card.Size = new Vector2(Size.X, _card.GetCombinedMinimumSize().Y);
		UpdateMinimumSize();
	}
}
