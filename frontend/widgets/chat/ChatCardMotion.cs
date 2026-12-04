using System;
using Godot;

// Brings in and takes away the card it is a child of: grows or shrinks it, slides it and
// fades it, each at its own speed. Enters with the settings the message arrived with, and
// leaves with those at the time of leaving.
public partial class ChatCardMotion : Node
{
	// A control with a scale of exactly 0 has no way back from the screen to itself.
	private const float SmallestScale = 0.001f;

	private readonly ChatMotionRun _enter;
	private readonly ChatStyle _style;
	// Null until it leaves.
	private ChatMotionRun _leave;
	// Set while leaving: what to call when the card is gone.
	private Action _gone;

	// Godot needs a constructor without parameters.
	public ChatCardMotion() { }

	public ChatCardMotion(ChatStyle style)
	{
		_enter = new ChatMotionRun(style.Enter, entering: true);
		_style = style;
	}

	// At once, so the card never shows at rest first.
	public override void _Ready()
	{
		Apply();
	}

	public override void _Process(double delta)
	{
		// Leaving carries on from wherever entering has got to.
		_enter.Update(delta);
		if (_gone is not null)
			_leave.Update(delta);

		Apply();

		if (_gone is not null && _leave.IsDone)
		{
			SetProcess(false);
			_gone();
		}
		// Nothing left to do until it leaves.
		else if (_gone is null && _enter.IsDone)
		{
			SetProcess(false);
		}
	}

	// Calls gone when the card has left, which is at once with every part off.
	public void Leave(Action gone)
	{
		_leave = new ChatMotionRun(_style.Leave, entering: false);
		// A leave with nothing to show is done before it starts.
		if (_leave.IsDone)
		{
			gone();
			return;
		}

		_gone = gone;
		SetProcess(true);
	}

	// The entry only sets the card's size, so the rest is ours.
	private void Apply()
	{
		var card = GetParent<Control>();
		bool leaving = _gone is not null;

		// Grows from the middle.
		card.PivotOffset = card.Size / 2;
		float scale = _enter.Scale * (leaving ? _leave.Scale : 1);
		card.Scale = Vector2.One * Mathf.Max(scale, SmallestScale);
		card.Position = _enter.Offset + (leaving ? _leave.Offset : Vector2.Zero);
		card.Modulate = new Color(1, 1, 1, _enter.Alpha * (leaving ? _leave.Alpha : 1));
	}
}
