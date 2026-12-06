using System;
using Godot;

// The outline around a selected widget, with its title, a handle to scale it and, for
// widgets that can resize, one on each edge.
public partial class SelectionBox : Control
{
	private const float HandleSize = 16;

	private static readonly Vector2I[] Sides = [Vector2I.Left, Vector2I.Right, Vector2I.Up, Vector2I.Down];

	private readonly Panel _handle = NewHandle();
	// In the same order as Sides.
	private readonly Panel[] _edges = [NewHandle(), NewHandle(), NewHandle(), NewHandle()];
	private readonly SelectionTag _tag = new();
	private readonly SelectionOutline _outline = new();
	// How the tag and the handles appear, once the outline is traced.
	private Transition _tagPop;
	private Transition _handlePop;
	private Transition[] _edgePops;

	// Godot needs a constructor without parameters.
	public SelectionBox() { }

	public SelectionBox(OverlayWidget target)
	{
		Target = target;
	}

	// The widget we outline.
	public OverlayWidget Target { get; }

	// Whether we are animating out, after which we free ourselves.
	public bool IsEnding { get; private set; }

	public override void _Ready()
	{
		// Clicks go through to what is behind us.
		MouseFilter = MouseFilterEnum.Ignore;

		// Before the handles, so they are drawn on top of these.
		AddChild(_outline);
		AddChild(_tag);
		_tagPop = Transition.Attach(_tag, TransitionStyle.PopIn);

		// The corner, then the middle of each edge.
		Place(_handle, Vector2.One);
		for (int i = 0; i < Sides.Length; i++)
			Place(_edges[i], Middle(Sides[i]));

		_handlePop = PopOf(_handle);
		_edgePops = Array.ConvertAll(_edges, PopOf);

		Follow();
		_outline.Trace();
	}

	// Every frame, so the box stays on the widget.
	public override void _Process(double delta)
	{
		if (!IsInstanceValid(Target))
		{
			IsEnding = true;
			QueueFree();
			return;
		}

		// A deleted widget can't stay selected.
		if (Target.Deleted)
			End();

		Follow();

		if (!IsEnding)
		{
			if (_outline.IsNearlyTraced)
				Pop();
			return;
		}

		// The reverse of appearing: the lines go once the rest nearly has.
		if (_tagPop.Shown <= 0.05f)
			_outline.Retract();
		if (_outline.IsGone && !_tag.Visible)
			QueueFree();
	}

	// The tag and handles go first, then the outline.
	public void End()
	{
		if (IsEnding)
			return;

		IsEnding = true;
		foreach (Transition pop in (Transition[])[_tagPop, _handlePop, .. _edgePops])
		{
			pop.Style = TransitionStyle.PopOut;
			pop.Hide();
		}
	}

	private void Follow()
	{
		Rect2 bounds = Target.Bounds.Grow(Target.SelectionPadding);
		Position = bounds.Position;
		Size = bounds.Size;
		_tag.ShowAt(WidgetTitle.Of(Target.Name), bounds.Position);
	}

	public bool IsOnHandle(Vector2 point)
	{
		return HandleRect(Vector2.One).HasPoint(point);
	}

	// The side whose handle is at that point, or zero for none.
	public Vector2I EdgeAt(Vector2 point)
	{
		if (!CanResizeTarget)
			return Vector2I.Zero;

		int index = Array.FindIndex(Sides, side => HandleRect(Middle(side)).HasPoint(point));
		return index < 0 ? Vector2I.Zero : Sides[index];
	}

	private bool CanResizeTarget => Target is BoxWidget { CanResize: true };

	// Asking again once they are there changes nothing.
	private void Pop()
	{
		_tagPop.Show();
		_handlePop.Show();
		foreach (Transition pop in _edgePops)
		{
			if (CanResizeTarget)
				pop.Show();
			else
				pop.Snap(false);
		}
	}

	private static Transition PopOf(Panel handle)
	{
		// Grows around its centre.
		handle.PivotOffset = Vector2.One * HandleSize / 2;
		return Transition.Attach(handle, TransitionStyle.PopIn);
	}

	// The middle of an edge, as a point of the box from 0 to 1.
	private static Vector2 Middle(Vector2I side) => (Vector2.One + side) / 2;

	// Where a handle is on the screen at full size, so it works while still popping.
	private Rect2 HandleRect(Vector2 at)
	{
		Vector2 size = Vector2.One * HandleSize;
		return new Rect2(GlobalPosition + Size * at - size / 2, size);
	}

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
