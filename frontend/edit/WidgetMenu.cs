using Godot;

// The dropdown for a right-clicked widget, opened at the mouse.
// It is placed inside our parent, which covers the screen.
public partial class WidgetMenu : Node
{
	private PopupList _list;

	// True while the click being handled is one that closed the menu.
	public bool ClosedByClick { get; private set; }

	// Runs before the click reaches anything, wherever it is, top bar included.
	public override void _Input(InputEvent @event)
	{
		if (@event is not InputEventMouseButton { Pressed: true } click
			|| click.ButtonIndex is not (MouseButton.Left or MouseButton.Right))
			return;

		ClosedByClick = _list?.IsOpen == true && !_list.ContainsPoint(click.Position);
		if (ClosedByClick)
			Close();
	}

	public override void _Notification(int what)
	{
		// Also close when another program takes over.
		if (what == NotificationWMWindowFocusOut)
			Close();
	}

	public void Open(OverlayWidget widget, Vector2 mouse)
	{
		_list?.QueueFree();
		_list = new PopupList(Entries(widget));
		var screen = GetParent<Control>();
		screen.AddChild(_list);
		_list.Open();

		// Moved left or up where it would leave the screen.
		_list.Position = mouse.Min(screen.Size - _list.GetCombinedMinimumSize());
	}

	public void Close()
	{
		_list?.Close();
	}

	// These only log until the next iteration.
	private static MenuEntry[] Entries(OverlayWidget widget)
	{
		return
		[
			new MenuEntry("Bring to front", () => Log.Info($"bring {widget.Name} to front: not built yet")),
			new MenuEntry("Send to back", () => Log.Info($"send {widget.Name} to back: not built yet")),
		];
	}
}
