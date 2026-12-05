using System;
using Godot;

// Dragging something to the other edge of the screen: top and bottom, or left and
// right. An icon follows the cursor, on a layer of its own above the UI.
public partial class EdgeDrag : CanvasLayer
{
	private const int AboveEverything = 100;
	// The mouse has to move this far, so a plain click is not a drag.
	private const float Threshold = 8;
	// Releasing this close to an edge puts it there.
	private const float SnapZone = 150;

	private readonly TextureRect _icon = new() { MouseFilter = Control.MouseFilterEnum.Ignore };
	// Whether the edges are left and right.
	private readonly bool _sideways;
	private Transition _appearance;
	// Where the button went down, or null if it is not held.
	private Vector2? _pressedAt;

	// Godot needs a constructor without parameters.
	public EdgeDrag() { }

	public EdgeDrag(bool sideways)
	{
		_sideways = sideways;
	}

	// True from the moment the mouse has moved far enough, until release.
	public bool IsDragging { get; private set; }

	// Raised on release near an edge: true for the bottom or the right one.
	public event Action<bool> Dropped;

	public override void _Ready()
	{
		Layer = AboveEverything;
		_icon.Texture = Icons.Load("up-down");
		AddChild(_icon);
		_icon.Resized += () => _icon.PivotOffset = _icon.Size / 2;
		// The same arrows, on their side.
		if (_sideways)
			_icon.RotationDegrees = 90;
		_appearance = Transition.Attach(_icon, TransitionStyle.Pop);
	}

	// Before the GUI, so we also see the release and cancel keys.
	public override void _Input(InputEvent @event)
	{
		if (_pressedAt is null)
			return;

		if (@event is InputEventMouseMotion motion)
			Follow(motion.Position);
		else if (@event is InputEventMouseButton { ButtonIndex: MouseButton.Left, Pressed: false } release)
			Release(release.Position);
		else if (@event is InputEventMouseButton { ButtonIndex: MouseButton.Right, Pressed: true }
			|| @event.IsActionPressed("ui_cancel"))
		{
			Cancel();
			GetViewport().SetInputAsHandled();
		}
	}

	public override void _Notification(int what)
	{
		// The release would not reach us.
		if (what == NotificationWMWindowFocusOut)
			Cancel();
	}

	// Called when the left button goes down on what can be dragged.
	public void Press(Vector2 mouse)
	{
		_pressedAt = mouse;
	}

	public void Cancel()
	{
		_pressedAt = null;

		if (!IsDragging)
			return;

		IsDragging = false;
		_appearance.Hide();
	}

	private void Follow(Vector2 mouse)
	{
		if (!IsDragging && mouse.DistanceTo(_pressedAt.Value) >= Threshold)
		{
			IsDragging = true;
			_appearance.Show();
		}

		// Right of the cursor, so the cursor does not cover it.
		_icon.Position = (mouse + new Vector2(16, -_icon.Size.Y / 2)).Round();
	}

	private void Release(Vector2 mouse)
	{
		bool dragged = IsDragging;
		Cancel();

		if (!dragged)
			return;

		Vector2 screen = GetViewport().GetVisibleRect().Size;
		float at = _sideways ? mouse.X : mouse.Y;
		float length = _sideways ? screen.X : screen.Y;

		if (at <= SnapZone)
			Dropped?.Invoke(false);
		else if (at >= length - SnapZone)
			Dropped?.Invoke(true);
	}
}
