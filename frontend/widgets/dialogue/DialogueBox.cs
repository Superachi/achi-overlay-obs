using System;
using Godot;

// The box of a dialogue widget, which comes and goes with the chat's motions and holds
// one message at a time. It is as big as the widget, and grows upward for a message
// that doesn't fit.
public partial class DialogueBox : Control
{
	// The box and what is in it, moved up when taller than us. Our own position is for
	// entering and leaving.
	private readonly Control _frame = new() { MouseFilter = MouseFilterEnum.Ignore };
	// Holds the frame and is moved by the accent, as neither of the others can be: the
	// box is moved by entering and leaving, the frame is placed every frame.
	private readonly Control _accent = new() { MouseFilter = MouseFilterEnum.Ignore };
	private AccentPlayer _accentPlayer;
	// Whether the message coming in is to play the accent as it shows.
	private bool _accentWanted;
	private bool _revealed;
	// What an empty box says in edit mode.
	private readonly CenteredText _note = new(new TextStyle(20) { Transparency = 0.5f })
		{ Value = "Dialogue" };
	private readonly Surface _surface;
	private readonly ChatCardMotion _motion;
	private ChatCard _card;
	// The message before it, shown until the new one has its layout.
	private ChatCard _previous;
	// Frames the card has been drawn: its height is only right after its first layout.
	private int _age;

	public bool IsLeaving { get; private set; }

	// Godot needs a constructor without parameters.
	public DialogueBox() { }

	public DialogueBox(ChatStyle style, AccentStyle accent)
	{
		MouseFilter = MouseFilterEnum.Ignore;
		SetAnchorsPreset(LayoutPreset.FullRect);
		_surface = new Surface(style.Card);
		AddChild(_accent);
		_accent.SetAnchorsPreset(LayoutPreset.FullRect);
		_accentPlayer = new AccentPlayer(_accent, accent);
		AddChild(_accentPlayer);
		_accent.AddChild(_frame);
		_frame.AddChild(_surface);
		_surface.SetAnchorsPreset(LayoutPreset.FullRect);
		_frame.AddChild(_note);
		_note.SetAnchorsPreset(LayoutPreset.FullRect);
		_motion = new ChatCardMotion(style);
		AddChild(_motion);
	}

	public override void _Process(double delta)
	{
		_note.Visible = _card is null && EditMode.Editing;
		if (_card is not null && IsVisibleInTree())
			_age++;
		Fit();
	}

	// Replaces the message in the box, or empties it with null. accent: the box moves, with
	// the accent's settings, as the message shows.
	public void Hold(ChatCard card, bool accent = false)
	{
		_accentWanted = accent && card is not null;
		_revealed = false;
		// One that never showed has nothing to hand over.
		if (card is not null && _age > 1)
		{
			Remove(ref _previous);
			_previous = _card;
		}
		else
		{
			_card?.QueueFree();
			if (card is null)
				Remove(ref _previous);
		}

		_card = card;
		_age = 0;
		if (card is not null)
		{
			card.BoxShown = false;
			// Until it is in its place.
			card.Modulate = Colors.Transparent;
			_frame.AddChild(card);
			_note.Visible = false;
		}

		Fit();
	}

	// The message has its layout and shows: the moment for the accent.
	private void Reveal()
	{
		if (_revealed)
			return;

		_revealed = true;
		if (_accentWanted)
			_accentPlayer.Play(_frame.Position + _frame.Size / 2);
	}

	// Hidden at once: freeing waits for the end of the frame.
	private static void Remove(ref ChatCard card)
	{
		if (card is null)
			return;

		card.Visible = false;
		card.QueueFree();
		card = null;
	}

	// Calls gone once it has left.
	public void Leave(Action gone)
	{
		IsLeaving = true;
		_motion.Leave(gone);
	}

	// Done every frame, as a control grows to its minimum size but doesn't shrink back.
	private void Fit()
	{
		float height = Size.Y;
		bool shows = false;
		if (_card is not null)
		{
			// Before layout the text wraps after every letter, which is far too tall.
			if (_age > 1)
			{
				height = Mathf.Max(height, _card.GetCombinedMinimumSize().Y);
				_card.Modulate = Colors.White;
				Remove(ref _previous);
				shows = true;
			}
			else if (_previous is not null)
				height = Mathf.Max(height, _previous.Size.Y);

			_card.Size = new Vector2(Size.X, height);
		}

		_frame.Position = new Vector2(0, Size.Y - height);
		_frame.Size = new Vector2(Size.X, height);
		// After the frame is placed, as the accent turns around its middle.
		if (shows)
			Reveal();
	}
}
