using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

// Arranging the widgets. Switched from the top bar.
// Looks for widgets next to itself, under the same parent.
public partial class EditMode : CanvasLayer
{
	// Above the widgets (0), below the top bar (2).
	private const int EditLayer = 1;

	// Covers the screen and gets the clicks the top bar and modals leave.
	private readonly Control _catcher = new() { Visible = false };
	// Over the catcher, and there also while we are off.
	private readonly Control _panels = new() { MouseFilter = Control.MouseFilterEnum.Ignore };
	private readonly Selection _box = new();
	private readonly BoundsOutlines _bounds;
	private readonly EditHistory _history = new();
	private readonly KeyRepeat _repeat = new();
	private readonly WidgetMenu _menu = new();
	private readonly WidgetActions _actions;
	// The drag in progress, or null.
	private WidgetDrag _drag;
	// The open config menu, if any.
	private ConfigMenu _properties;

	// Godot needs a constructor without parameters.
	public EditMode() { }

	public EditMode(TwitchChannel channel)
	{
		_bounds = new BoundsOutlines(Widgets) { Visible = false };
		_actions = new WidgetActions(_history, Widgets, Add, ShowProperties, channel);
	}

	public bool IsOn => _catcher.Visible;

	// Every FloatingPanel goes in here: only siblings can be in front of or behind
	// each other.
	public Control Panels => _panels;

	// Whether every widget gets an outline while we are on.
	public bool ShowBounds
	{
		get => _bounds.Visible;
		set => _bounds.Visible = value;
	}

	// While this returns true, clicks leave the selection alone.
	public Func<bool> IsBlocked { get; set; } = () => false;

	// Where on the screen our own panels may go, such as clear of the top bar.
	public Func<Rect2> FreeArea { get; set; }

	public override void _Ready()
	{
		Layer = EditLayer;

		AddChild(_catcher);
		_catcher.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
		_catcher.GuiInput += OnMouse;
		// Before the selection, which draws over it.
		_catcher.AddChild(_bounds);
		_catcher.AddChild(_box);
		AddChild(_panels);
		_panels.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
		AddChild(_history);
		AddChild(_repeat);
		_repeat.CanRepeat = CanUseHistory;
		// Its list is added next to it, so over the panels.
		_panels.AddChild(_menu);
	}

	// Ctrl+Z and Ctrl+Y, once or held down.
	public override void _UnhandledKeyInput(InputEvent @event)
	{
		if (!CanUseHistory())
			return;

		if (@event is not InputEventKey { Pressed: true, Echo: false, CtrlPressed: true } key)
			return;

		// The widget may be about to change under its menu.
		_menu.Close();

		if (key.Keycode == Key.Z)
			_repeat.Start(Key.Z, _history.Undo);
		else if (key.Keycode == Key.Y)
			_repeat.Start(Key.Y, _history.Redo);
		else
			return;

		GetViewport().SetInputAsHandled();
	}

	public void Set(bool on)
	{
		_catcher.Visible = on;
		EndDrag();
		_menu.Close();
		_box.Clear();
		Log.Info(on ? "edit mode on" : "edit mode off");
	}

	// A new widget with default settings, such as "chat" or "log".
	public void AddWidget(string type)
	{
		_menu.Close();
		_actions.AddNew(type);
	}

	// Images that were just dropped onto the overlay.
	public void RecordDrop(IReadOnlyList<OverlayWidget> widgets)
	{
		_menu.Close();
		_history.Drop(widgets);
	}

	private void Add(OverlayWidget widget)
	{
		GetParent().AddChild(widget);
		_box.Target = widget;
	}

	// One menu at a time, which stays while its widget stays selected.
	private void ShowProperties(OverlayWidget widget)
	{
		if (IsInstanceValid(_properties))
			_properties.Close();

		_box.Target = widget;
		_properties = new ConfigMenu(widget, widget.ConfigTabs(_actions),
			() => _box.Target == widget, FreeArea);
		_panels.AddChild(_properties);
	}

	private bool CanUseHistory()
	{
		// A held button may be dragging a slider.
		return IsOn && _drag is null && !Modal.IsOpen && !Input.IsMouseButtonPressed(MouseButton.Left);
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
		else if (@event is InputEventMouseButton { ButtonIndex: MouseButton.Right, Pressed: true } right)
		{
			OpenMenu(right.GlobalPosition);
		}
		else if (@event is InputEventMouseMotion motion)
		{
			_drag?.Update(motion.GlobalPosition);
		}
	}

	// On the handle, starts scaling. Otherwise selects what is under the mouse,
	// which can then be dragged.
	private void Press(Vector2 mouse)
	{
		// A click that closes the widget menu does nothing else.
		if (IsBlocked() || _menu.ClosedByClick)
			return;

		// Before the widgets, so another widget can't cover a handle.
		_drag = HandleDrag(mouse);
		if (_drag is not null)
			return;

		// Empty space gives null, which selects nothing.
		OverlayWidget widget = WidgetAt(mouse);
		_box.Target = widget;
		if (widget is not null)
			_drag = new MoveDrag(widget, mouse);

		Log.Info(widget is null ? "nothing selected" : $"selected {WidgetTitle.Of(widget.Name)}");
	}

	// The drag for the selection handle at that point, or null if there is none.
	private WidgetDrag HandleDrag(Vector2 mouse)
	{
		if (_box.IsOnHandle(mouse))
			return new ScaleDrag(_box.Target, mouse);

		Vector2I side = _box.EdgeAt(mouse);
		return side == Vector2I.Zero ? null : new ResizeDrag((BoxWidget)_box.Target, side, mouse);
	}

	// Selects the right-clicked widget and shows its options.
	private void OpenMenu(Vector2 mouse)
	{
		if (IsBlocked() || _drag is not null)
			return;

		OverlayWidget widget = WidgetAt(mouse);
		if (widget is null)
			return;

		_box.Target = widget;
		_menu.Open(widget.Menu(_actions), mouse, FreeArea());
	}

	private void EndDrag()
	{
		_drag?.Finish(_history);
		_drag = null;
	}

	private IEnumerable<OverlayWidget> Widgets()
	{
		return GetParent().GetChildren()
			.OfType<OverlayWidget>()
			.Where(widget => !widget.IsQueuedForDeletion() && !widget.Deleted);
	}

	// The widget drawn on top at that point: the highest layer, and among
	// equals the one added last.
	private OverlayWidget WidgetAt(Vector2 point)
	{
		return Widgets()
			.Where(widget => widget.Bounds.HasPoint(point))
			.OrderBy(widget => widget.ZIndex)
			.LastOrDefault();
	}
}
