using System.Linq;
using Godot;

// A row of buttons and dropdowns that shows while the mouse is at the top.
public partial class TopBar : CanvasLayer
{
	private const float ShowZone = 40;
	private const int Padding = 8;

	private readonly PanelContainer _panel = new() { Visible = false };
	private readonly HBoxContainer _row = new();
	// False until the mouse moves, so the bar is hidden at the start.
	private bool _mouseInWindow;

	// Godot needs a constructor without parameters.
	public TopBar() { }

	public TopBar(Control[] left, Control[] right)
	{
		foreach (Control item in left)
			_row.AddChild(item);

		// Takes up the free space, which pushes the rest to the right edge.
		_row.AddChild(new Control { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill });

		foreach (Control item in right)
			_row.AddChild(item);
	}

	public override void _Ready()
	{
		// Space between the edges of the bar and its items.
		var margin = new MarginContainer();
		foreach (string side in new[] { "left", "top", "right", "bottom" })
			margin.AddThemeConstantOverride($"margin_{side}", Padding);

		_row.AddThemeConstantOverride("separation", Padding);
		margin.AddChild(_row);
		_panel.AddChild(margin);
		AddChild(_panel);
		// Full width, as high as its items need.
		_panel.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.TopWide);
		GetWindow().MouseExited += OnMouseExitedWindow;
	}

	public override void _ExitTree()
	{
		GetWindow().MouseExited -= OnMouseExitedWindow;
	}

	public override void _Input(InputEvent @event)
	{
		if (@event is InputEventMouseMotion)
			_mouseInWindow = true;
	}

	public override void _Process(double delta)
	{
		if (IsDropdownOpen())
			return;

		float y = GetViewport().GetMousePosition().Y;

		if (!_mouseInWindow)
			_panel.Visible = false;
		else if (y < ShowZone)
			_panel.Visible = true;
		else if (y > _panel.Size.Y)
			_panel.Visible = false;
	}

	private bool IsDropdownOpen()
	{
		return _row.GetChildren().OfType<Dropdown>().Any(dropdown => dropdown.GetPopup().Visible);
	}

	private void OnMouseExitedWindow()
	{
		_mouseInWindow = false;
	}
}
