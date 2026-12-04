using System;
using System.Linq;
using Godot;

// A row of buttons and dropdowns that shows while the mouse is at the top,
// or for as long as KeepShown says so.
public partial class TopBar : CanvasLayer
{
	// Above the edit mode (1), below modals (50).
	private const int BarLayer = 2;
	private const float ShowZone = 40;
	private const int Padding = 8;
	private const float GlideSpeed = 15;
	// Seconds the mouse has to be off the bar before it hides.
	private const double HideDelay = 0.5;

	private readonly PanelContainer _panel = new();
	private readonly HBoxContainer _row = new();
	// Glides the panel in from above the screen.
	private Transition _glide;
	// False until the mouse moves, so the bar is hidden at the start.
	private bool _mouseInWindow;
	private double _timeAway;

	// As of the last frame. A click that closes a menu is handled after the menu
	// has closed, so asking the dropdowns at that moment would be too late.
	public bool IsMenuOpen { get; private set; }

	// While this returns true, the bar stays, wherever the mouse is.
	public Func<bool> KeepShown { get; set; } = () => false;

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
		Layer = BarLayer;
		margin.AddChild(_row);
		_panel.AddChild(margin);
		AddChild(_panel);
		// Full width, as high as its items need.
		_panel.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.TopWide);
		// From just out of sight, which depends on how high the items made it.
		_glide = Transition.Attach(_panel, new TransitionStyle(GlideSpeed, Fade: false,
			SlideFrom: new Vector2(0, -_panel.GetCombinedMinimumSize().Y)));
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
		IsMenuOpen = IsDropdownOpen();

		// While a dropdown is open, the bar stays as it is.
		if (Modal.IsOpen)
			HideForModal();
		else if (KeepShown())
			StayOpen();
		else if (IsMenuOpen)
			_timeAway = 0;
		else
			ChooseTarget(delta);
	}

	private void ChooseTarget(double delta)
	{
		float y = GetViewport().GetMousePosition().Y;

		if (_mouseInWindow && y < ShowZone)
		{
			_glide.Show();
			_timeAway = 0;
		}
		else if (_mouseInWindow && y <= _panel.Size.Y)
		{
			_timeAway = 0;
		}
		else
		{
			_timeAway += delta;

			if (_timeAway >= HideDelay)
				_glide.Hide();
		}
	}

	private void StayOpen()
	{
		_glide.Show();
		_timeAway = 0;
	}

	// At once, without the usual delay.
	private void HideForModal()
	{
		foreach (Dropdown dropdown in _row.GetChildren().OfType<Dropdown>())
			dropdown.CloseList();

		_glide.Hide();
	}

	private bool IsDropdownOpen()
	{
		return _row.GetChildren().OfType<Dropdown>().Any(dropdown => dropdown.IsOpen);
	}

	private void OnMouseExitedWindow()
	{
		_mouseInWindow = false;
	}
}
