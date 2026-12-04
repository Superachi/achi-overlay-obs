using Godot;

// The outline around the selected widget.
public partial class SelectionBox : Panel
{
	// The widget to outline, or null for none.
	public OverlayWidget Target { get; set; }

	public override void _Ready()
	{
		// Looks defined in theme.tres.
		ThemeTypeVariation = "SelectionBox";
		// Clicks go through to what is behind us.
		MouseFilter = MouseFilterEnum.Ignore;
		Visible = false;
	}

	// Every frame, so the box stays on the widget.
	public override void _Process(double delta)
	{
		Visible = Target is not null;
		if (Target is null)
			return;

		Rect2 bounds = Target.Bounds;
		Position = bounds.Position;
		Size = bounds.Size;
	}
}
