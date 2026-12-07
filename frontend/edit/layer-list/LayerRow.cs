using System;
using Godot;

// One widget in the list: its eye, its lock, and its title, which selects it, opens its
// menu and can be dragged. A row only shows what it is told, so several can be selected.
public partial class LayerRow : HBoxContainer
{
	private const float HiddenAlpha = 0.45f;

	private readonly ActionButton _eye;
	private readonly ActionButton _lock;
	private readonly LayerTitle _title;
	private bool? _shownHidden;
	private bool? _shownLocked;

	// Godot needs a constructor without parameters.
	public LayerRow() { }

	// onMenu gets where the title was right-clicked.
	public LayerRow(OverlayWidget widget, Action<OverlayWidget> onSelect,
		Action<OverlayWidget> onEye, Action<OverlayWidget> onLock,
		Action<OverlayWidget, Vector2> onMenu)
	{
		Widget = widget;
		_eye = new ActionButton(new MenuEntry("", () => onEye(widget),
			Tooltip: "Show or hide", Icon: Icons.Load("eye")));
		_lock = new ActionButton(new MenuEntry("", () => onLock(widget),
			Tooltip: "Lock or unlock: clicks on the overlay go through a locked widget",
			Icon: Icons.Load("lock-open")));
		_title = new LayerTitle(widget, () => onSelect(widget), mouse => onMenu(widget, mouse))
		{
			SizeFlagsHorizontal = SizeFlags.ExpandFill,
		};
		AddChild(_eye);
		AddChild(_lock);
		AddChild(_title);
	}

	public OverlayWidget Widget { get; }

	// Called every frame, as undo and redo change widgets without telling us.
	public void Sync(bool selected)
	{
		if (_title.IsOn != selected)
			_title.ShowState(selected);

		SyncEye();
		SyncLock();
	}

	private void SyncEye()
	{
		if (_shownHidden == Widget.IsHidden)
			return;

		_shownHidden = Widget.IsHidden;
		_eye.Icon = Icons.Load(Widget.IsHidden ? "eye-slash" : "eye");
		_title.Modulate = new Color(1, 1, 1, Widget.IsHidden ? HiddenAlpha : 1);
	}

	private void SyncLock()
	{
		if (_shownLocked == Widget.IsLocked)
			return;

		_shownLocked = Widget.IsLocked;
		_lock.Icon = Icons.Load(Widget.IsLocked ? "lock" : "lock-open");
	}
}
