using System;
using Godot;

// Red lines over a 9-sliced picture where its borders cut it, to help setting them,
// which can be dragged. Add one over the Surface that draws the picture, the size of its
// box: it shows itself while the widget is selected and the picture's settings are open.
// The widget gives DragAt to edit mode through IGuideDraggable, and pads its selection
// while the lines show, so its resize handles stay clear of them.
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

	// How much room a widget's selection leaves around the box while the lines show.
	public const float SelectionRoom = 12;

	private readonly OverlayWidget _widget;
	private readonly TextureStyle _texture;
	// Whether the picture is drawn at all, for a widget that can leave it out.
	private readonly Func<bool> _drawn;
	private readonly NineSliceStyle _style;
	// The borders as drawn, in pixels of the image.
	private Vector4 _borders;

	// Godot needs a constructor without parameters.
	public NineSliceGuides() { }

	public NineSliceGuides(OverlayWidget widget, TextureStyle texture, Func<bool> drawn = null)
	{
		_widget = widget;
		_texture = texture;
		_drawn = drawn;
		_style = texture.Slice;
		MouseFilter = MouseFilterEnum.Ignore;
		Visible = false;
		SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
	}

	public override void _Process(double delta)
	{
		// There is nothing to cut without a picture.
		Visible = _widget.IsSelected && _texture.SettingsOpen > 0 && _texture.Sliced
			&& _texture.ImageSize != Vector2.Zero && _drawn?.Invoke() != false;
		if (!Visible)
			return;

		_borders = _style.Fitted(_texture.ImageSize, Size);
		QueueRedraw();
	}

	// A drag of the border whose line is at the mouse, or null if none is.
	public WidgetDrag DragAt(Vector2 mouse)
	{
		if (!Visible)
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
		return new SettingDrag(_widget, _style, Properties[grabbed], saved,
			position => Mathf.Clamp(Mathf.RoundToInt(
				drawn + direction * (Along(grabbed, ToLocal(position)) - Along(grabbed, start)) / scale),
				0, Mathf.RoundToInt(Along(grabbed, _texture.ImageSize))));
	}

	public override void _Draw()
	{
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
		bool flipped = horizontal ? _widget.FlipH : _widget.FlipV;
		// From the far edge for right and bottom; flipping swaps the ends.
		float at = far != flipped ? length - border : border;
		return Mathf.Clamp(at, 0, length);
	}

	// +1 if moving along the axis (right, down) thickens the border, else -1.
	private float Inward(int side)
	{
		bool flipped = side % 2 == 0 ? _widget.FlipH : _widget.FlipV;
		return (side >= 2) != flipped ? -1 : 1;
	}

	private static float Along(int side, Vector2 point) => side % 2 == 0 ? point.X : point.Y;

	private Vector2 ToLocal(Vector2 mouse) => GetGlobalTransform().AffineInverse() * mouse;

	// How much the screen magnifies us, never zero.
	private Vector2 Scale2() => GetGlobalTransform().Scale.Abs().Max(new Vector2(0.01f, 0.01f));
}
