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

	public DialogueBox(ChatStyle style)
	{
		MouseFilter = MouseFilterEnum.Ignore;
		SetAnchorsPreset(LayoutPreset.FullRect);
		_surface = new Surface(style.Card);
		AddChild(_frame);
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

	// Replaces the message in the box, or empties it with null.
	public void Hold(ChatCard card)
	{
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
		if (_card is not null)
		{
			// Before layout the text wraps after every letter, which is far too tall.
			if (_age > 1)
			{
				height = Mathf.Max(height, _card.GetCombinedMinimumSize().Y);
				_card.Modulate = Colors.White;
				Remove(ref _previous);
			}
			else if (_previous is not null)
				height = Mathf.Max(height, _previous.Size.Y);

			_card.Size = new Vector2(Size.X, height);
		}

		_frame.Position = new Vector2(0, Size.Y - height);
		_frame.Size = new Vector2(Size.X, height);
	}
}
