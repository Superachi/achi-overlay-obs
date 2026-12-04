using System;
using Godot;

// Drags one edge of a box widget, changing its width or height. The opposite edge stays put.
public class ResizeDrag : WidgetDrag
{
	private readonly BoxWidget _box;
	// Which edge: one of Vector2I.Left, Right, Up (top) and Down (bottom).
	private readonly Vector2I _side;
	private readonly Vector2 _startMouse;
	private readonly Vector2 _startPosition;
	private readonly Vector2 _startSize;

	public ResizeDrag(BoxWidget widget, Vector2I side, Vector2 mouse) : base(widget)
	{
		_box = widget;
		_side = side;
		_startMouse = mouse;
		_startPosition = widget.Position;
		_startSize = widget.Size;
	}

	public override void Update(Vector2 mouse)
	{
		Vector2 moved = (mouse - _startMouse) / _box.Scale;
		Vector2 screen = _box.GetViewportRect().Size;
		Vector2 size = _startSize;
		Vector2 position = _startPosition;
		int axis = _side.X != 0 ? 0 : 1;
		int direction = _side[axis];
		float scale = _box.Scale[axis];
		float start = _startSize[axis];

		// A widget hanging off the screen can't shrink out of sight. How far it
		// reaches past the far limit, from the edge that stays put:
		float needed = direction > 0
			? OverlayWidget.MinVisible - _startPosition[axis]
			: _startPosition[axis] + start * scale - (screen[axis] - OverlayWidget.MinVisible);
		float smallest = Math.Max(BoxWidget.MinSide, MathF.Ceiling(needed / scale));
		float largest = axis == 0 ? BoxWidget.MaxWidth : BoxWidget.MaxHeight;

		// One already outside the limits doesn't jump on the first move.
		size[axis] = Math.Clamp(MathF.Round(start + direction * moved[axis]),
			Math.Min(smallest, start), Math.Max(largest, start));

		// The left or top edge moves the position along.
		if (direction < 0)
			position[axis] = MathF.Round(position[axis] - (size[axis] - start) * scale);

		_box.Width = size.X;
		_box.Height = size.Y;
		_box.Position = position;
	}

	public override void Finish(EditHistory history)
	{
		history.Resized(_box, _startSize, _startPosition);
	}
}
