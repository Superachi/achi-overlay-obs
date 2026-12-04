using Godot;

// The changes made in edit mode, which can be undone and redone.
// Anything that changes a widget goes through here.
public partial class EditHistory : Node
{
	// Godot's own history. It is not a node, so we free it ourselves.
	private readonly UndoRedo _actions = new();

	public override void _Notification(int what)
	{
		if (what == NotificationPredelete)
			_actions.Free();
	}

	public void Move(OverlayWidget widget, Vector2 from, Vector2 to)
	{
		// A click without moving is not a change.
		if (from == to)
			return;

		_actions.CreateAction($"Move {widget.Name}");
		_actions.AddDoProperty(widget, Control.PropertyName.Position, to);
		_actions.AddUndoProperty(widget, Control.PropertyName.Position, from);
		_actions.CommitAction();
	}

	public void Scale(OverlayWidget widget, float from, float to)
	{
		if (from == to)
			return;

		_actions.CreateAction($"Scale {widget.Name}");
		_actions.AddDoProperty(widget, Control.PropertyName.Scale, Vector2.One * to);
		_actions.AddUndoProperty(widget, Control.PropertyName.Scale, Vector2.One * from);
		_actions.CommitAction();
	}

	public void Undo()
	{
		if (!_actions.HasUndo())
			return;

		// Asked first, as undoing steps back to the action before.
		string name = _actions.GetCurrentActionName();
		_actions.Undo();
		Log.Info($"undo: {name}");
	}

	public void Redo()
	{
		if (!_actions.HasRedo())
			return;

		_actions.Redo();
		Log.Info($"redo: {_actions.GetCurrentActionName()}");
	}
}
