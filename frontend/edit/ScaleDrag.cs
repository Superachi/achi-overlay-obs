using System;
using Godot;

// Scales evenly from the bottom-right corner. The top-left corner stays put.
public class ScaleDrag : WidgetDrag
{
	private readonly float _start;
	// From the mouse to the bottom-right corner of the widget.
	private readonly Vector2 _grabOffset;
	private readonly float _smallest;
	private readonly float _largest;

	public ScaleDrag(OverlayWidget widget, Vector2 mouse) : base(widget)
	{
		_start = widget.Scale.X;
		_grabOffset = widget.Bounds.End - mouse;

		Vector2 size = widget.Size;
		// A widget hanging off the left or top of the screen can't shrink out of sight.
		float onScreen = Math.Max((OverlayWidget.MinVisible - widget.Position.X) / size.X,
			(OverlayWidget.MinVisible - widget.Position.Y) / size.Y);
		// One already outside the limits doesn't jump on the first move.
		_smallest = Math.Min(Math.Max(OverlayWidget.MinScale, onScreen), _start);
		_largest = Math.Max(OverlayWidget.MaxScale, _start);
	}

	public override void Update(Vector2 mouse)
	{
		Vector2 corner = mouse + _grabOffset - Widget.Position;
		// The scale whose corner, along the diagonal, is nearest to the mouse.
		float scale = corner.Dot(Widget.Size) / Widget.Size.LengthSquared();

		Widget.Scale = Vector2.One * Math.Clamp(scale, _smallest, _largest);
	}

	public override void Finish(EditHistory history)
	{
		history.Scale(Widget, _start, Widget.Scale.X);
	}
}
