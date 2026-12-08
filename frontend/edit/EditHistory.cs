using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

// One property of a widget going from one value to another.
public record Change(StringName Property, Variant From, Variant To);

// The changes made in edit mode, which can be undone and redone.
// Anything that changes a widget goes through here.
public partial class EditHistory : Node
{
	private static readonly Logger _log = Log.For("Edit");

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

		Record($"Move {WidgetTitle.Of(widget.Name)}", widget,
			new Change(Control.PropertyName.Position, from, to));
	}

	public void Scale(OverlayWidget widget, float from, float to)
	{
		if (from == to)
			return;

		Record($"Scale {WidgetTitle.Of(widget.Name)}", widget,
			new Change(Control.PropertyName.Scale, Vector2.One * from, Vector2.One * to));
	}

	public void Layer(OverlayWidget widget, int from, int to)
	{
		if (from == to)
			return;

		Record($"Layer {WidgetTitle.Of(widget.Name)}", widget,
			new Change(CanvasItem.PropertyName.ZIndex, from, to));
	}

	public void SetHidden(OverlayWidget widget, bool hidden)
	{
		if (hidden == widget.IsHidden)
			return;

		Record($"{(hidden ? "Hide" : "Show")} {WidgetTitle.Of(widget.Name)}", widget,
			new Change(OverlayWidget.PropertyName.IsHidden, widget.IsHidden, hidden));
	}

	public void SetLocked(OverlayWidget widget, bool locked)
	{
		if (locked == widget.IsLocked)
			return;

		Record($"{(locked ? "Lock" : "Unlock")} {WidgetTitle.Of(widget.Name)}", widget,
			new Change(OverlayWidget.PropertyName.IsLocked, widget.IsLocked, locked));
		_log.Debug(locked ? "locked {Widget}" : "unlocked {Widget}", WidgetTitle.Of(widget.Name));
	}

	// Gives the widgets, from back to front, layers that draw them in that order. The
	// layers in use stay in use as far as they can, and all of it is one action.
	public void Reorder(IReadOnlyList<OverlayWidget> backToFront)
	{
		int[] layers = backToFront.Select(widget => widget.ZIndex).Order().ToArray();
		// Each its own, so the order doesn't depend on the order in the tree.
		for (int i = 1; i < layers.Length; i++)
			layers[i] = Math.Max(layers[i], layers[i - 1] + 1);
		// Within the range Godot allows.
		for (int i = 0; i < layers.Length; i++)
			layers[i] = Math.Min(layers[i], (int)RenderingServer.CanvasItemZMax - (layers.Length - 1 - i));

		_actions.CreateAction("Reorder widgets");
		for (int i = 0; i < layers.Length; i++)
		{
			OverlayWidget widget = backToFront[i];
			if (widget.ZIndex != layers[i])
				Add(widget, new Change(CanvasItem.PropertyName.ZIndex, widget.ZIndex, layers[i]));
		}
		_actions.CommitAction();
	}

	// A given scale, moving too if that would leave the widget off the screen.
	// Scrolled changes that follow each other quickly become one action.
	public void SetScale(OverlayWidget widget, float scale, bool scrolled = false)
	{
		Vector2 position = widget.KeepOnScreen(widget.Position, scale).Round();
		if (widget.Scale == Vector2.One * scale && position == widget.Position)
			return;

		// Godot merges an action into the one before if both have the same name and
		// are less than 0.8 s apart. It keeps the first old and the last new values.
		// Its own name, so a scroll never swallows another kind of change.
		_actions.CreateAction($"{(scrolled ? "Scroll scale" : "Scale")} {WidgetTitle.Of(widget.Name)}",
			scrolled ? UndoRedo.MergeMode.Ends : UndoRedo.MergeMode.Disable);
		Add(widget,
			new Change(Control.PropertyName.Scale, widget.Scale, Vector2.One * scale),
			new Change(Control.PropertyName.Position, widget.Position, position));
		_actions.CommitAction();
	}

	// Any other number on a widget. Scrolled changes merge, as for the scale.
	public void SetNumber(OverlayWidget widget, StringName property, float value, bool scrolled = false)
	{
		float old = widget.Get(property).AsSingle();
		if (value == old)
			return;

		_actions.CreateAction($"{(scrolled ? "Scroll" : "Set")} {property} of {WidgetTitle.Of(widget.Name)}",
			scrolled ? UndoRedo.MergeMode.Ends : UndoRedo.MergeMode.Disable);
		Add(widget, new Change(property, old, value));
		_actions.CommitAction();
	}

	// A value in an object of a widget's own settings, saved along with the widget.
	// The value has to be of the property's type. Scrolled changes merge.
	public void SetSetting(OverlayWidget widget, GodotObject settings, StringName property,
		Variant value, bool scrolled = false)
	{
		Variant old = settings.Get(property);
		if (value.Obj.Equals(old.Obj))
			return;

		// Objects can share property names, so scrolls only merge within one of them.
		string within = scrolled ? $" ({settings.GetInstanceId()})" : "";
		_actions.CreateAction(
			$"{(scrolled ? "Scroll" : "Set")} {property} of {WidgetTitle.Of(widget.Name)}{within}",
			scrolled ? UndoRedo.MergeMode.Ends : UndoRedo.MergeMode.Disable);
		_actions.AddDoProperty(settings, property, value);
		_actions.AddUndoProperty(settings, property, old);
		// With no changes of its own, this only adds the saving.
		Add(widget);
		_actions.CommitAction();
	}

	// Several values in such an object, as one action. box is a new width and height that
	// goes with them, for a BoxWidget.
	public void SetSettings(OverlayWidget widget, GodotObject settings,
		IEnumerable<(StringName Property, Variant Value)> values, Vector2? box = null)
	{
		var changed = values
			.Where(value => !value.Value.Obj.Equals(settings.Get(value.Property).Obj))
			.ToArray();
		Change[] resize = box is Vector2 size && widget is BoxWidget boxed ? Resizing(boxed, size) : [];
		if (changed.Length == 0 && resize.Length == 0)
			return;

		_actions.CreateAction($"Copy settings of {WidgetTitle.Of(widget.Name)}");
		foreach ((StringName property, Variant value) in changed)
		{
			_actions.AddDoProperty(settings, property, value);
			_actions.AddUndoProperty(settings, property, settings.Get(property));
		}
		Add(widget, resize);
		_actions.CommitAction();
	}

	public void FlipHorizontally(OverlayWidget widget)
	{
		Record($"Flip {WidgetTitle.Of(widget.Name)} horizontally", widget,
			new Change(OverlayWidget.PropertyName.FlipH, widget.FlipH, !widget.FlipH));
	}

	public void FlipVertically(OverlayWidget widget)
	{
		Record($"Flip {WidgetTitle.Of(widget.Name)} vertically", widget,
			new Change(OverlayWidget.PropertyName.FlipV, widget.FlipV, !widget.FlipV));
	}

	public void Delete(OverlayWidget widget)
	{
		Record($"Delete {WidgetTitle.Of(widget.Name)}", widget,
			new Change(OverlayWidget.PropertyName.Deleted, false, true));
	}

	// All images from one drop are one action.
	public void Drop(IReadOnlyList<OverlayWidget> widgets)
	{
		string what = widgets.Count == 1 ? WidgetTitle.Of(widgets[0].Name) : $"{widgets.Count} images";

		Show($"Drop {what}", widgets);
	}

	public void AddNew(OverlayWidget widget)
	{
		Show($"Add {WidgetTitle.Of(widget.Name)}", [widget]);
	}

	public void Duplicate(OverlayWidget original, OverlayWidget copy)
	{
		Show($"Duplicate {WidgetTitle.Of(original.Name)} as {WidgetTitle.Of(copy.Name)}", [copy]);
	}

	// For new widgets, which are on screen already: undo soft deletes them,
	// redo brings them back.
	private void Show(string name, IReadOnlyList<OverlayWidget> widgets)
	{
		_actions.CreateAction(name);
		foreach (OverlayWidget widget in widgets)
		{
			widget.Appear();
			Add(widget, new Change(OverlayWidget.PropertyName.Deleted, true, false));
		}
		_actions.CommitAction();
	}

	// A new width and height, moving too if that would leave the widget off the screen.
	public void Resize(BoxWidget widget, Vector2 size)
	{
		Change[] changes = Resizing(widget, size);
		if (changes.Length > 0)
			Record($"Resize {WidgetTitle.Of(widget.Name)}", widget, changes);
	}

	// What giving a widget this size changes: nothing, if it has it already.
	private static Change[] Resizing(BoxWidget widget, Vector2 size)
	{
		var old = new Vector2(widget.Width, widget.Height);
		if (size == old)
			return [];

		Vector2 position = widget.KeepOnScreen(widget.Position, newSize: size).Round();
		return SizeChanges(old, widget.Position, size, position);
	}

	// After a drag on an edge: the widget already has its new size and position.
	public void Resized(BoxWidget widget, Vector2 fromSize, Vector2 fromPosition)
	{
		var size = new Vector2(widget.Width, widget.Height);
		if (size != fromSize)
		{
			Record($"Resize {WidgetTitle.Of(widget.Name)}", widget,
				SizeChanges(fromSize, fromPosition, size, widget.Position));
		}
	}

	private static Change[] SizeChanges(Vector2 fromSize, Vector2 fromPosition, Vector2 size,
		Vector2 position)
	{
		return [
			new Change(BoxWidget.PropertyName.Width, fromSize.X, size.X),
			new Change(BoxWidget.PropertyName.Height, fromSize.Y, size.Y),
			new Change(Control.PropertyName.Position, fromPosition, position),
		];
	}

	// Not a widget's value, and it saves itself.
	public void SetChannel(TwitchChannel channel, string name)
	{
		if (name == channel.Current)
			return;

		_actions.CreateAction($"Set channel to \"{name}\"");
		_actions.AddDoProperty(channel, TwitchChannel.PropertyName.Current, name);
		_actions.AddUndoProperty(channel, TwitchChannel.PropertyName.Current, channel.Current);
		_actions.CommitAction();
	}

	// Forgets everything that can be undone or redone, such as when the widgets it
	// points at were replaced by another layout.
	public void Clear()
	{
		_actions.ClearHistory();
		_log.Info("edit history cleared");
	}

	public void Undo()
	{
		if (!_actions.HasUndo())
			return;

		// Asked first, as undoing steps back to the action before.
		string name = _actions.GetCurrentActionName();
		_actions.Undo();
		_log.Info("undo: {Name}", name);
	}

	public void Redo()
	{
		if (!_actions.HasRedo())
			return;

		_actions.Redo();
		_log.Info("redo: {Name}", _actions.GetCurrentActionName());
	}

	// An action on one widget, applied at once.
	private void Record(string name, OverlayWidget widget, params Change[] changes)
	{
		_actions.CreateAction(name);
		Add(widget, changes);
		_actions.CommitAction();
	}

	// Adds a widget's changes to the action being built. The widget is saved when
	// they are applied, and after each undo and redo.
	private void Add(OverlayWidget widget, params Change[] changes)
	{
		Callable save = new Callable(widget, OverlayWidget.MethodName.SaveToLayout);

		// They run in the order added: set the values first, then save them.
		foreach (Change change in changes)
		{
			_actions.AddDoProperty(widget, change.Property, change.To);
			_actions.AddUndoProperty(widget, change.Property, change.From);
		}

		_actions.AddDoMethod(save);
		_actions.AddUndoMethod(save);
	}
}
