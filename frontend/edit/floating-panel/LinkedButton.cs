using Godot;

// A button that opens a linked window, and closes it when pressed again. It always
// shows the window icon, so every button that opens one must be this.
public partial class LinkedButton : ActionButton
{
	private readonly LinkedWindow _window;
	private LinkedPanel _panel;

	// Godot needs a constructor without parameters.
	public LinkedButton() { }

	public LinkedButton(string label, LinkedWindow window, string tooltip = null)
		: base(new MenuEntry(label, Icon: Icons.Load("window-restore"), Tooltip: tooltip))
	{
		_window = window;
	}

	protected override void OnPressed()
	{
		if (IsInstanceValid(_panel) && !_panel.IsClosing)
			_panel.Close();
		else
			_panel = LinkedPanel.Open(this, _window);
	}
}
