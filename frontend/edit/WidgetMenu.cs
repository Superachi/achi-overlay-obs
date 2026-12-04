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

	// The menu stays within the free area, given on screen.
	public void Open(MenuEntry[] entries, Vector2 mouse, Rect2 free)
	{
		_list?.QueueFree();
		_list = new PopupList(entries);
		var screen = GetParent<Control>();
		screen.AddChild(_list);
		_list.Open();

		// Moved where it would leave the free area.
		Vector2 size = _list.GetCombinedMinimumSize();
		_list.Position = mouse.Clamp(free.Position, (free.End - size).Max(free.Position));
		// Having had to move up, its submenus build upwards as well.
		_list.Upwards = _list.Position.Y < mouse.Y;
	}

	public void Close()
	{
		_list?.Close();
	}
}
