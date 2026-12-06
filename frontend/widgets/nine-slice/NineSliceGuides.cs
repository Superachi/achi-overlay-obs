using Godot;

// Red lines over a NineSlice where its borders cut the picture, to help setting them,
// which can be dragged. Fills the NineSlice and starts hidden; the NineSlice keeps its
// values current.
public partial class NineSliceGuides : Control
{
	// How close, in screen pixels, the mouse has to be to grab a line.
	private const float Grab = 6;
	// Two screen pixels thick, like the selection outline.
	private const float Thickness = 2;

	// The sides in the order left, top, right, bottom, as in Borders.
	private static readonly StringName[] Properties = [
		NineSliceStyle.PropertyName.BorderLeft, NineSliceStyle.PropertyName.BorderTop,
		NineSliceStyle.PropertyName.BorderRight, NineSliceStyle.PropertyName.BorderBottom,
	];

	private readonly NineSliceStyle _style;
	private Vector4 _borders;
	private bool _flipH;
	private bool _flipV;
	private bool _hasPicture;
	private Vector2 _cell;

	public NineSliceGuides(NineSliceStyle style)
	{
		_style = style;
		MouseFilter = MouseFilterEnum.Ignore;
		Visible = false;
	}

	// What is drawn now: the borders in pixels of the image, the flips, and whether
	// there is a picture at all (there is nothing to cut without one).
	// cell is the size of one picture, which is the most a border can be.
	public void Update(Vector4 borders, bool flipH, bool flipV, bool hasPicture, Vector2 cell)
	{
		_cell = cell;
		_borders = borders;
		_flipH = flipH;
		_flipV = flipV;
		_hasPicture = hasPicture;
		if (Visible)
			QueueRedraw();
	}

	// A drag of the border whose line is at the mouse, or null if none is.
	public WidgetDrag DragAt(OverlayWidget widget, Vector2 mouse)
	{
		if (!Visible || !_hasPicture)
			return null;

		Vector2 start = ToLocal(mouse);
		Vector2 grab = Vector2.One * Grab / Scale2();
		if (!new Rect2(Vector2.Zero, Size).Grow(Grab).HasPoint(start))
			return null;

		// The nearest line within reach, which a corner shares between two.
		int nearest = -1;
		float closest = float.MaxValue;
		for (int side = 0; side < 4; side++)
		{
			float distance = Mathf.Abs(Along(side, start) - Line(side));
			if (distance <= (side % 2 == 0 ? grab.X : grab.Y) && distance < closest)
				(nearest, closest) = (side, distance);
		}

		if (nearest < 0)
			return null;

		int grabbed = nearest;
		float scale = _style.ImageScale;
		float direction = Inward(grabbed);
		// From where the line is drawn, which is less than the setting if it was shrunk to fit,
		// so the line doesn't jump.
		int drawn = Mathf.RoundToInt(_borders[grabbed]);
		int saved = _style.Get(Properties[grabbed]).AsInt32();
		return new SettingDrag(widget, _style, Properties[grabbed], saved,
			position => Mathf.Clamp(Mathf.RoundToInt(
				drawn + direction * (Along(grabbed, ToLocal(position)) - Along(grabbed, start)) / scale),
				0, Mathf.RoundToInt(Along(grabbed, _cell))));
	}

	public override void _Draw()
	{
		if (!_hasPicture)
			return;

		Vector2 thick = Vector2.One * Thickness / Scale2();
		for (int side = 0; side < 4; side++)
		{
			float at = Line(side);
			Rect2 line = side % 2 == 0
				? new Rect2(at - thick.X / 2, 0, thick.X, Size.Y)
				: new Rect2(0, at - thick.Y / 2, Size.X, thick.Y);
			DrawRect(line, Palette.Guide);
		}
	}

	// Where a side's line is, along its axis, kept inside the box.
	private float Line(int side)
	{
		float border = _borders[side] * _style.ImageScale;
		bool horizontal = side % 2 == 0;
		float length = horizontal ? Size.X : Size.Y;
		bool far = side >= 2;
		bool flipped = horizontal ? _flipH : _flipV;
		// From the far edge for right and bottom; flipping swaps the ends.
		float at = far != flipped ? length - border : border;
		return Mathf.Clamp(at, 0, length);
	}

	// +1 if moving along the axis (right, down) thickens the border, else -1.
	private float Inward(int side)
	{
		bool flipped = side % 2 == 0 ? _flipH : _flipV;
		return (side >= 2) != flipped ? -1 : 1;
	}

	private static float Along(int side, Vector2 point) => side % 2 == 0 ? point.X : point.Y;

	private Vector2 ToLocal(Vector2 mouse) => GetGlobalTransform().AffineInverse() * mouse;

	// How much the screen magnifies us, never zero.
	private Vector2 Scale2() => GetGlobalTransform().Scale.Abs().Max(new Vector2(0.01f, 0.01f));
}
