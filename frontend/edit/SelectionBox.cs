using System;
using Godot;

// The outline around the selected widget, with its title, a handle to scale it and, for
// widgets that can resize, one on each edge.
public partial class SelectionBox : Panel
{
	private const float HandleSize = 16;

	private static readonly Vector2I[] Sides = [Vector2I.Left, Vector2I.Right, Vector2I.Up, Vector2I.Down];

	private readonly Panel _handle = NewHandle();
	// In the same order as Sides.
	private readonly Panel[] _edges = [NewHandle(), NewHandle(), NewHandle(), NewHandle()];
	private readonly SelectionTag _tag = new();

	// The widget to outline, or null for none.
	public OverlayWidget Target { get; set; }

	public override void _Ready()
	{
		// Looks defined in theme.tres.
		ThemeTypeVariation = "SelectionBox";
		// Clicks go through to what is behind us.
		MouseFilter = MouseFilterEnum.Ignore;
		Visible = false;

		// Before the handles, so they are drawn on top of it.
		AddChild(_tag);

		// The corner, then the middle of each edge.
		Place(_handle, Vector2.One);
		for (int i = 0; i < Sides.Length; i++)
			Place(_edges[i], (Vector2.One + Sides[i]) / 2);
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

		foreach (Panel edge in _edges)
			edge.Visible = CanResizeTarget;

		Rect2 bounds = Target.Bounds;
		Position = bounds.Position;
		Size = bounds.Size;
		_tag.ShowAt(WidgetTitle.Of(Target.Name), bounds.Position);
	}

	public bool IsOnHandle(Vector2 point)
	{
		return Target is not null && _handle.GetGlobalRect().HasPoint(point);
	}

	// The side whose handle is at that point, or zero for none.
	public Vector2I EdgeAt(Vector2 point)
	{
		if (!CanResizeTarget)
			return Vector2I.Zero;

		int index = Array.FindIndex(_edges, edge => edge.GetGlobalRect().HasPoint(point));
		return index < 0 ? Vector2I.Zero : Sides[index];
	}

	private bool CanResizeTarget => Target is BoxWidget { CanResize: true };

	private static Panel NewHandle()
	{
		return new Panel { ThemeTypeVariation = "SelectionHandle", MouseFilter = MouseFilterEnum.Ignore };
	}

	// Centred on a point of the box, given from 0 to 1, and stays there as we resize.
	private void Place(Panel handle, Vector2 at)
	{
		AddChild(handle);
		handle.AnchorLeft = handle.AnchorRight = at.X;
		handle.AnchorTop = handle.AnchorBottom = at.Y;
		handle.OffsetLeft = handle.OffsetTop = -HandleSize / 2;
		handle.OffsetRight = handle.OffsetBottom = HandleSize / 2;
	}
}
