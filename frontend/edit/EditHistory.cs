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

		Record($"Move {widget.Name}", widget, Control.PropertyName.Position, from, to);
	}

	public void Scale(OverlayWidget widget, float from, float to)
	{
		if (from == to)
			return;

		Record($"Scale {widget.Name}", widget, Control.PropertyName.Scale,
			Vector2.One * from, Vector2.One * to);
	}

	public void Layer(OverlayWidget widget, int from, int to)
	{
		if (from == to)
			return;

		Record($"Layer {widget.Name}", widget, CanvasItem.PropertyName.ZIndex, from, to);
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

	// Applies the change. The widget is saved then, and after each undo and redo.
	private void Record(string name, OverlayWidget widget, StringName property,
		Variant from, Variant to)
	{
		Callable save = Callable.From(() => LayoutLoader.SaveWidget(widget));

		_actions.CreateAction(name);
		// They run in the order added: set the value first, then save it.
		_actions.AddDoProperty(widget, property, to);
		_actions.AddDoMethod(save);
		_actions.AddUndoProperty(widget, property, from);
		_actions.AddUndoMethod(save);
		_actions.CommitAction();
	}
}
