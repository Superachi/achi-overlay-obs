using Godot;

// The outline around the selected widget, with a handle to scale it.
public partial class SelectionBox : Panel
{
	private const float HandleSize = 16;

	private readonly Panel _handle = new()
	{
		ThemeTypeVariation = "SelectionHandle",
		MouseFilter = MouseFilterEnum.Ignore
	};

	// The widget to outline, or null for none.
	public OverlayWidget Target { get; set; }

	public override void _Ready()
	{
		// Looks defined in theme.tres.
		ThemeTypeVariation = "SelectionBox";
		// Clicks go through to what is behind us.
		MouseFilter = MouseFilterEnum.Ignore;
		Visible = false;

		AddChild(_handle);
		// Centred on the bottom-right corner, and stays there as we resize.
		_handle.SetAnchorsPreset(LayoutPreset.BottomRight);
		_handle.OffsetLeft = _handle.OffsetTop = -HandleSize / 2;
		_handle.OffsetRight = _handle.OffsetBottom = HandleSize / 2;
	}

	// Every frame, so the box stays on the widget.
	public override void _Process(double delta)
	{
		// A deleted widget can't stay selected.
		if (Target?.Deleted == true)
			Target = null;

		Visible = Target is not null;
		if (Target is null)
			return;

		Rect2 bounds = Target.Bounds;
		Position = bounds.Position;
		Size = bounds.Size;
	}

	public bool IsOnHandle(Vector2 point)
	{
		return Target is not null && _handle.GetGlobalRect().HasPoint(point);
	}
}
