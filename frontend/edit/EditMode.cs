using System;
using System.Linq;
using Godot;

// Arranging the widgets. Switched from the top bar.
// Looks for widgets next to itself, under the same parent.
public partial class EditMode : CanvasLayer
{
	// Above the widgets (0), below the top bar (2).
	private const int EditLayer = 1;
	// How much of a moved widget has to stay on the screen.
	private const float MinVisible = 20;

	// Covers the screen and gets the clicks the top bar and modals leave.
	private readonly Control _catcher = new() { Visible = false };
	private readonly SelectionBox _box = new();
	private readonly EditHistory _history = new();
	private bool _dragging;
	// From the mouse to the top-left corner of the dragged widget.
	private Vector2 _grabOffset;
	// Where the dragged widget was before the drag.
	private Vector2 _dragStart;

	public bool IsOn => _catcher.Visible;

	// While this returns true, clicks leave the selection alone.
	public Func<bool> IsBlocked { get; set; } = () => false;

	public override void _Ready()
	{
		Layer = EditLayer;

		AddChild(_catcher);
		_catcher.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
		_catcher.GuiInput += OnMouse;
		_catcher.AddChild(_box);
		AddChild(_history);
	}

	// Ctrl+Z and Ctrl+Y.
	public override void _UnhandledKeyInput(InputEvent @event)
	{
		if (!IsOn || _dragging || Modal.IsOpen)
			return;

		if (@event is not InputEventKey { Pressed: true, Echo: false, CtrlPressed: true } key)
			return;

		if (key.Keycode == Key.Z)
			_history.Undo();
		else if (key.Keycode == Key.Y)
			_history.Redo();
		else
			return;

		GetViewport().SetInputAsHandled();
	}

	public void Set(bool on)
	{
		_catcher.Visible = on;
		EndDrag();
		_box.Target = null;
		Log.Info(on ? "edit mode on" : "edit mode off");
	}

	// The catcher keeps getting these while the button is held, wherever the mouse is.
	private void OnMouse(InputEvent @event)
	{
		if (@event is InputEventMouseButton { ButtonIndex: MouseButton.Left } click)
		{
			if (click.Pressed)
				Press(click.GlobalPosition);
			else
				EndDrag();
		}
		else if (@event is InputEventMouseMotion motion && _dragging)
		{
			Drag(motion.GlobalPosition);
		}
	}

	// Selects what is under the mouse, which can then be dragged.
	private void Press(Vector2 mouse)
	{
		if (IsBlocked())
			return;

		// Empty space gives null, which selects nothing.
		OverlayWidget widget = WidgetAt(mouse);
		_box.Target = widget;
		_dragging = widget is not null;
		if (_dragging)
		{
			_dragStart = widget.Position;
			_grabOffset = widget.Position - mouse;
		}

		Log.Info(widget is null ? "nothing selected" : $"selected {widget.Name}");
	}

	private void Drag(Vector2 mouse)
	{
		OverlayWidget widget = _box.Target;
		Vector2 screen = _catcher.Size;
		Vector2 lowest = Vector2.One * MinVisible - widget.Bounds.Size;
		Vector2 highest = screen - Vector2.One * MinVisible;

		// Whole pixels, so images stay sharp.
		widget.Position = (mouse + _grabOffset).Clamp(lowest, highest).Round();
	}

	// One drag, from press to release, is one change in the history.
	private void EndDrag()
	{
		if (!_dragging)
			return;

		_dragging = false;
		_history.Move(_box.Target, _dragStart, _box.Target.Position);
	}

	// The widget drawn on top at that point: the highest layer, and among
	// equals the one added last.
	private OverlayWidget WidgetAt(Vector2 point)
	{
		return GetParent().GetChildren()
			.OfType<OverlayWidget>()
			.Where(widget => !widget.IsQueuedForDeletion() && widget.Bounds.HasPoint(point))
			.OrderBy(widget => widget.ZIndex)
			.LastOrDefault();
	}
}
