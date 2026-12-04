using System;
using System.Linq;
using Godot;

// Arranging the widgets. Switched from the top bar.
// Looks for widgets next to itself, under the same parent.
public partial class EditMode : CanvasLayer
{
	// Above the widgets (0), below the top bar (2).
	private const int EditLayer = 1;

	// Covers the screen and gets the clicks the top bar and modals leave.
	private readonly Control _catcher = new() { Visible = false };
	private readonly SelectionBox _box = new();

	public bool IsOn => _catcher.Visible;

	// While this returns true, clicks leave the selection alone.
	public Func<bool> IsBlocked { get; set; } = () => false;

	public override void _Ready()
	{
		Layer = EditLayer;

		AddChild(_catcher);
		_catcher.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
		_catcher.GuiInput += OnClick;
		_catcher.AddChild(_box);
	}

	public void Set(bool on)
	{
		_catcher.Visible = on;
		_box.Target = null;
		Log.Info(on ? "edit mode on" : "edit mode off");
	}

	private void OnClick(InputEvent @event)
	{
		if (@event is not InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left } click)
			return;

		if (IsBlocked())
			return;

		// Empty space gives null, which selects nothing.
		_box.Target = WidgetAt(click.GlobalPosition);
		Log.Info(_box.Target is null ? "nothing selected" : $"selected {_box.Target.Name}");
	}

	// The widget drawn on top at that point: the highest layer, and among
	// equals the one added last.
	private OverlayWidget WidgetAt(Vector2 point)
	{
		return GetParent().GetChildren()
			.OfType<OverlayWidget>()
			.Where(widget => !widget.IsQueuedForDeletion() && widget.Bounds.HasPoint(point))
			.OrderBy(widget => widget.ZIndex)
			.LastOrDefault();
	}
}
