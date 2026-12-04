using Godot;

// A button that opens a list of entries below itself, or above where there is no room.
public partial class Dropdown : ActionButton
{
	// Space between the button and its list.
	private const float Gap = 4;

	private readonly PopupList _list;

	// Godot needs a constructor without parameters.
	public Dropdown() { }

	public Dropdown(MenuEntry entry) : base(entry)
	{
		_list = new PopupList(entry.Children ?? []);
	}

	public bool IsOpen => _list.IsOpen;

	public void CloseList()
	{
		_list.Close();
	}

	public override void _Ready()
	{
		base._Ready();
		AddChild(_list);
	}

	// Closes on a click anywhere else.
	public override void _Input(InputEvent @event)
	{
		if (!IsOpen || @event is not InputEventMouseButton { Pressed: true } click)
			return;

		// A click on our own button is left to OnPressed, which closes too.
		if (!GetGlobalRect().HasPoint(click.Position) && !_list.ContainsPoint(click.Position))
			_list.Close();
	}

	public override void _Notification(int what)
	{
		// Also close when another program takes over.
		if (what == NotificationWMWindowFocusOut)
			_list?.Close();
	}

	protected override void OnPressed()
	{
		if (IsOpen)
		{
			_list.Close();
			return;
		}

		Place();
		_list.Open();
	}

	private void Place()
	{
		float height = _list.GetCombinedMinimumSize().Y;
		bool below = GlobalPosition.Y + Size.Y + Gap + height <= GetViewportRect().Size.Y;

		_list.Upwards = !below;
		_list.Position = new Vector2(0, below ? Size.Y + Gap : -Gap - height);
		// Grows out of the side nearest the button.
		_list.PivotOffset = new Vector2(0, below ? 0 : height);
	}
}
