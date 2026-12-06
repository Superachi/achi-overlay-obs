using System;
using System.Linq;
using Godot;

// A row of buttons and dropdowns that shows while the mouse is at its edge of the
// screen, the top or the bottom, or for as long as KeepShown says so.
// It can be dragged from one edge to the other.
public partial class TopBar : CanvasLayer
{
	private static readonly Logger _log = Log.For("Window");

	// Above the edit mode (1), below modals (50).
	private const int BarLayer = 2;
	private const float ShowZone = 40;
	private const int Padding = 8;
	private const float GlideSpeed = 15;
	// Seconds the mouse has to be off the bar before it hides.
	private const double HideDelay = 0.5;

	private readonly PanelContainer _panel = new();
	private readonly HBoxContainer _row = new();
	private readonly TopBarDrag _drag = new();
	// Glides the panel in from beyond its edge of the screen.
	private Transition _glide;
	private TransitionStyle _style;
	// The edge it was dragged to, until it has left the old one.
	private bool? _movingTo;
	// False until the mouse moves, so the bar is hidden at the start.
	private bool _mouseInWindow;
	private double _timeAway;

	// As of the last frame. A click that closes a menu is handled after the menu
	// has closed, so asking the dropdowns at that moment would be too late.
	public bool IsMenuOpen { get; private set; }

	// While this returns true, the bar stays, wherever the mouse is.
	public Func<bool> KeepShown { get; set; } = () => false;

	// Set before the bar is added to the tree.
	public bool AtBottom { get; set; }

	// The part of the screen the bar leaves free while it is shown.
	public Rect2 FreeArea
	{
		get
		{
			Vector2 screen = GetViewport().GetVisibleRect().Size;
			float height = _panel.Size.Y;
			return new Rect2(0, AtBottom ? 0 : height, screen.X, screen.Y - height);
		}
	}

	// Godot needs a constructor without parameters.
	public TopBar() { }

	public TopBar(Control[] left, Control[] right)
	{
		foreach (Control item in left)
			_row.AddChild(item);

		// Takes up the free space, which pushes the rest to the right edge.
		// Presses on it go on to the panel, to drag the bar.
		_row.AddChild(new Control
		{
			SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
			MouseFilter = Control.MouseFilterEnum.Pass
		});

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
		_style = new TransitionStyle(GlideSpeed, Fade: false);
		_glide = Transition.Attach(_panel, _style);
		_glide.Hidden += FinishMove;
		PlaceAtEdge();
		// Only what the buttons leave reaches the panel.
		_panel.GuiInput += OnPanelInput;
		AddChild(_drag);
		_drag.Dropped += MoveTo;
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
		{
			_drag.Cancel();
			HideForModal();
		}
		// Leaving its old edge: nothing may call it back.
		else if (_movingTo is not null)
			return;
		else if (_drag.IsDragging)
		{
			CloseLists();
			StayOpen();
		}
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
		// How far the mouse is from our edge.
		float distance = AtBottom ? GetViewport().GetVisibleRect().Size.Y - y : y;

		if (_mouseInWindow && distance < ShowZone)
		{
			_glide.Show();
			_timeAway = 0;
		}
		else if (_mouseInWindow && distance <= _panel.Size.Y)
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
		CloseLists();
		_glide.Hide();
	}

	private void CloseLists()
	{
		foreach (Dropdown dropdown in _row.GetChildren().OfType<Dropdown>())
			dropdown.CloseList();
	}

	// Rests against the edge, and slides in from just beyond it. How far that is
	// depends on how high the items made the panel.
	private void PlaceAtEdge()
	{
		float height = _panel.GetCombinedMinimumSize().Y;
		float screen = GetViewport().GetVisibleRect().Size.Y;

		_glide.Style = _style with { SlideFrom = new Vector2(0, AtBottom ? height : -height) };
		_glide.Rest = new Vector2(0, AtBottom ? screen - height : 0);
	}

	private void OnPanelInput(InputEvent @event)
	{
		if (@event is InputEventMouseButton { ButtonIndex: MouseButton.Left, Pressed: true } click)
			_drag.Press(click.GlobalPosition);
	}

	// Glides out first. FinishMove brings it in at the new edge.
	private void MoveTo(bool bottom)
	{
		if (bottom == AtBottom)
			return;

		_movingTo = bottom;
		CloseLists();
		_glide.Hide();
	}

	private void FinishMove()
	{
		if (_movingTo is not bool bottom)
			return;

		_movingTo = null;
		AtBottom = bottom;
		PlaceAtEdge();
		ConfigLoader.SaveTopBarEdge(bottom ? "bottom" : "top");
		_log.Info("top bar moved to the {Edge}", bottom ? "bottom" : "top");
		StayOpen();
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
