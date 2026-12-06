using System;
using Godot;

// Moves the selected widget a step at a time with the nudge keys (see NudgeKeys).
// Holding a key keeps stepping, and the whole hold is one step in the history.
public partial class Nudger : Node
{
	private readonly EditHistory _history;
	private readonly Func<OverlayWidget> _target;
	private readonly KeyRepeat _repeat = new() { RequiredModifier = Key.None };

	// Where the widget was when the hold began.
	private OverlayWidget _widget;
	private Vector2 _from;

	// Godot needs a constructor without parameters.
	public Nudger() { }

	// canNudge: whether nudging is allowed now, asked on every step of a hold.
	public Nudger(EditHistory history, Func<OverlayWidget> target, Func<bool> canNudge)
	{
		_history = history;
		_target = target;
		// Ctrl + key is undo and redo, so it never nudges.
		_repeat.CanRepeat = () => canNudge() && !Input.IsKeyPressed(Key.Ctrl);
		_repeat.Ended = Release;
	}

	public override void _Ready()
	{
		AddChild(_repeat);
	}

	// Starts a hold if the key is a nudge key and there is a widget. Whether it did.
	public bool Press(InputEventKey key)
	{
		Vector2I direction = NudgeKeys.Direction(key.Keycode);
		OverlayWidget widget = _target();
		if (widget is null || direction == Vector2I.Zero || key.AltPressed || key.MetaPressed)
			return false;

		_repeat.Start(key.Keycode, () => Step(widget, direction));
		return true;
	}

	private void Step(OverlayWidget widget, Vector2I direction)
	{
		// Shift makes it a big step, read at each step. The first step of a hold sets up.
		if (_widget is null)
		{
			_widget = widget;
			_from = widget.Position;
		}

		widget.Position = NudgeKeys.Stepped(widget, direction, big: Input.IsKeyPressed(Key.Shift));
	}

	// One history step for the whole hold. It also saves the widget.
	private void Release()
	{
		if (_widget is null)
			return;

		OverlayWidget widget = _widget;
		_widget = null;
		if (!IsInstanceValid(widget))
			return;

		_history.Move(widget, _from, widget.Position);
	}
}
