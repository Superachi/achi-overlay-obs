using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

// Arranging the widgets. Switched from the top bar.
// Looks for widgets next to itself, under the same parent.
public partial class EditMode : CanvasLayer
{
	private static readonly Logger _log = Log.For("Edit");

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
	private readonly Nudger _nudger;
	private readonly WidgetMenu _menu = new();
	private readonly WidgetActions _actions;
	// The widget list window, or the last one, and whether there should be one.
	private LayerList _layers;
	private bool _showList = true;
	// The drag in progress, or null.
	private WidgetDrag _drag;
	// The open config menu, if any.
	private ConfigMenu _properties;

	// Godot needs a constructor without parameters.
	public EditMode() { }

	public EditMode(TwitchChannel channel, TwitchAuth auth)
	{
		_nudger = new Nudger(_history, () => _box.Target, CanUseHistory);
		_bounds = new BoundsOutlines(() => Widgets().Where(widget => !widget.IsHidden)) { Visible = false };
		_actions = new WidgetActions(_history, Widgets, Add, ShowProperties, channel, auth,
			modal => AddChild(modal));
	}

	// Whether the widget list window is there while we are on.
	public bool ShowList
	{
		set
		{
			_showList = value;
			if (value)
				OpenList();
			else
				CloseList();
		}
	}

	// Where the widget list opens, or null for its usual place.
	public Vector2? ListPosition { get; set; }

	// What it was resized to, or null to fit its rows.
	public Vector2? ListSize { get; set; }

	// Makes the buttons at the top of each widget list.
	public Func<Control[]> ListTools { get; set; } = () => [];

	// The widget list was dragged or resized: see ListPosition and ListSize.
	public event Action ListChanged;

	// The widget list was closed with its own button or Escape.
	public event Action ListClosed;

	public bool IsOn => _catcher.Visible;

	// On, but out of sight until we are back: see SetPaused.
	public bool IsPaused { get; private set; }

	// Whether edit mode is on, for what only belongs there, such as a widget's hints.
	public static bool Editing { get; private set; }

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
		AddChild(_nudger);
		_repeat.CanRepeat = CanUseHistory;
		// Its list is added next to it, so over the panels.
		_panels.AddChild(_menu);
	}

	public override void _Process(double delta)
	{
		// Closing while we are on, and not asked to by us: the user did it.
		if (IsOn && _showList && IsInstanceValid(_layers) && _layers.IsClosing)
		{
			_showList = false;
			ListClosed?.Invoke();
		}
	}

	// Ctrl+Z and Ctrl+Y, and the nudge keys, once or held down.
	public override void _UnhandledKeyInput(InputEvent @event)
	{
		if (!CanUseHistory())
			return;

		if (@event is not InputEventKey { Pressed: true, Echo: false } key)
			return;

		if (!key.CtrlPressed)
		{
			if (_nudger.Press(key))
			{
				_menu.Close();
				GetViewport().SetInputAsHandled();
			}
			return;
		}

		// A held nudge is in the history before the undo or redo.
		_nudger.End();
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

	// Hides all of edit mode and its panels without closing anything, so the
	// selection, menus and file pickers are still there afterwards.
	public void SetPaused(bool paused)
	{
		// A drag or held nudge would not see its release.
		if (paused)
		{
			EndDrag();
			_nudger.End();
		}

		IsPaused = paused;
		Visible = !paused;
		Editing = IsOn && !paused;
		_log.Info("edit mode {State}", paused ? "paused" : "resumed");
	}

	public void Set(bool on)
	{
		IsPaused = false;
		Visible = true;
		_catcher.Visible = on;
		Editing = on;
		EndDrag();
		_menu.Close();
		_box.Clear();
		// Switching off closes it by itself, as it does a properties menu.
		if (on)
			OpenList();
		_log.Info("edit mode {State}", on ? "on" : "off");
	}

	// A menu below one of our panels' buttons.
	public void OpenMenuUnder(MenuEntry[] entries, Control button)
	{
		// The click that closed the menu does nothing else.
		if (_menu.ClosedByClick)
			return;

		Rect2 at = button.GetGlobalRect();
		_menu.Open(entries, new Vector2(at.Position.X, at.End.Y), FreeArea());
	}

	// Replaces the widgets with a saved layout's, or with the autosave from before the
	// last load if slot is null. Gives a message for the user if it failed.
	public string LoadLayout(string slot)
	{
		// Everything that points at the old widgets.
		EndDrag();
		_menu.Close();
		_box.Target = null;
		if (IsInstanceValid(_properties))
			_properties.Close();

		string problem = slot is null
			? LayoutSwitcher.RestoreBackup(GetParent())
			: LayoutSwitcher.Load(GetParent(), slot);

		// A failure leaves the widgets as they were, so their history still holds.
		if (problem is null)
			_history.Clear();

		return problem;
	}

	// A new widget with default settings, such as ChatWidget.TypeId.
	public void AddWidget(string type)
	{
		_menu.Close();
		_actions.AddNew(type);
	}

	// A file dropped at a point goes to the widget there if it wants it. Whether it did.
	public bool DropOnWidget(Vector2 point, string source)
	{
		if (Under(point) is not IImageDropTarget target || !target.TakeDroppedImage(source, _actions))
			return false;

		// As after any drop: an open widget menu would show the old image.
		_menu.Close();
		return true;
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

		// A held nudge ends here, not a frame later, so a drag can't be part of it.
		_nudger.End();

		// Before the widgets, so another widget can't cover a handle.
		_drag = HandleDrag(mouse);
		if (_drag is not null)
			return;

		// Empty space gives null, which selects nothing.
		OverlayWidget widget = Under(mouse);
		_box.Target = widget;
		if (widget is not null)
			_drag = new MoveDrag(widget, mouse);

		// Debug: every click on a widget would otherwise fill the log.
		if (widget is null)
			_log.Debug("nothing selected");
		else
			_log.Debug("selected {Widget}", WidgetTitle.Of(widget.Name));
	}

	// The drag for the selection handle at that point, or null if there is none.
	private WidgetDrag HandleDrag(Vector2 mouse)
	{
		if (_box.IsOnHandle(mouse))
			return new ScaleDrag(_box.Target, mouse);

		Vector2I side = _box.EdgeAt(mouse);
		if (side != Vector2I.Zero)
			return new ResizeDrag((BoxWidget)_box.Target, side, mouse);

		// The guide lines of a 9-slice.
		return NineSliceGuides.DragAt(_box.Target, mouse);
	}

	// Selects the right-clicked widget and shows its options. On empty space,
	// deselects and offers to add a widget there.
	private void OpenMenu(Vector2 mouse)
	{
		// A held nudge stops when a menu opens.
		_nudger.End();
		if (IsBlocked() || _drag is not null)
			return;

		OverlayWidget widget = Under(mouse);
		if (widget is not null)
		{
			ShowMenu(widget, mouse);
			return;
		}

		// The click that closed a menu does nothing else.
		if (_menu.ClosedByClick)
			return;

		_box.Target = null;
		MenuEntry title = new("Add widget", Style: PopupList.HeadingStyle);
		_menu.Open([title, .. AddWidgetEntries.Create(type => AddWidgetAt(type, mouse))],
			mouse, FreeArea());
	}

	private void AddWidgetAt(string type, Vector2 mouse)
	{
		_menu.Close();
		_actions.AddNew(type, mouse);
	}

	// Selects the widget and shows its options at the mouse.
	private void ShowMenu(OverlayWidget widget, Vector2 mouse)
	{
		_nudger.End();
		_box.Target = widget;
		_menu.Open(_actions.MenuFor(widget), mouse, FreeArea());
	}

	// Does nothing while we are off, it isn't wanted, or it is there already.
	private void OpenList()
	{
		if (!IsOn || !_showList || IsInstanceValid(_layers) && !_layers.IsClosing)
			return;

		_layers = new LayerList(InRenderOrder, _box, _history, ShowMenu, () => IsOn, FreeArea,
			ListTools())
		{
			OpensAt = ListPosition,
			UserSize = ListSize,
		};
		LayerList list = _layers;
		list.Changed += () =>
		{
			ListPosition = list.Position;
			ListSize = list.UserSize;
			ListChanged?.Invoke();
		};
		_panels.AddChild(_layers);
	}

	private void CloseList()
	{
		if (IsInstanceValid(_layers))
			_layers.Close();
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

	// Back to front: by layer, and among equals in the order added.
	private IEnumerable<OverlayWidget> InRenderOrder()
	{
		return Widgets().OrderBy(widget => widget.ZIndex);
	}

	// What a click at that point is for: the topmost widget there that is drawn and not
	// locked, or else the selected one, so a hidden or locked one can still be placed.
	private OverlayWidget Under(Vector2 point)
	{
		OverlayWidget top = InRenderOrder().LastOrDefault(widget =>
			!widget.IsHidden && !widget.IsLocked && widget.Bounds.HasPoint(point));
		if (top is not null)
			return top;

		OverlayWidget selected = _box.Target;
		return selected is not null && (selected.IsHidden || selected.IsLocked)
			&& selected.Bounds.HasPoint(point) ? selected : null;
	}
}
