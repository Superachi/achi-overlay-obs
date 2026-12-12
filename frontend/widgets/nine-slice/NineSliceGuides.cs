using System;
using System.Linq;
using Godot;

// Red lines over a 9-sliced picture where its borders cut it, to help setting them,
// which can be dragged. Every Surface has them, so any 9-slice does: they show while the
// widget they are in is selected and the picture's settings are open. As a child of the
// Surface they scale and flip with it.
public partial class NineSliceGuides : Control
{
	// How much room a widget's selection leaves around itself while lines show, so its
	// resize handles stay clear of them.
	public const float SelectionRoom = 12;
	// How close, in screen pixels, the mouse has to be to grab a line.
	private const float Grab = 6;
	// Two screen pixels thick, like the selection outline.
	private const float Thickness = 2;
	private const string Group = "nine_slice_guides";

	// The sides in the order left, top, right, bottom, as in Borders.
	private static readonly StringName[] Properties = [
		NineSliceStyle.PropertyName.BorderLeft, NineSliceStyle.PropertyName.BorderTop,
		NineSliceStyle.PropertyName.BorderRight, NineSliceStyle.PropertyName.BorderBottom,
	];

	// The picture drawn there, or null for none.
	private readonly Func<TextureStyle> _drawn;
	private OverlayWidget _widget;
	private TextureStyle _texture;
	// The borders as drawn, in pixels of the image.
	private Vector4 _borders;

	// Godot needs a constructor without parameters.
	public NineSliceGuides() { }

	public NineSliceGuides(Func<TextureStyle> drawn)
	{
		_drawn = drawn;
		MouseFilter = MouseFilterEnum.Ignore;
		Visible = false;
		// Over what the widget draws on top of the box, such as text.
		ZIndex = 1;
		SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
		AddToGroup(Group);
	}

	// Whether any lines show in the widget.
	public static bool ShownOn(OverlayWidget widget) => Shown(widget).Any();

	// A drag of the border whose line is at the mouse, or null if none is.
	public static WidgetDrag DragAt(OverlayWidget widget, Vector2 mouse) =>
		Shown(widget).Select(guides => guides.DragAt(mouse)).FirstOrDefault(drag => drag != null);

	private static System.Collections.Generic.IEnumerable<NineSliceGuides> Shown(OverlayWidget widget) =>
		widget?.IsInsideTree() == true
			? widget.GetTree().GetNodesInGroup(Group).OfType<NineSliceGuides>()
				.Where(guides => guides._widget == widget && guides.IsVisibleInTree())
			: [];

	public override void _EnterTree()
	{
		Node parent = GetParent();
		while (parent is not null and not OverlayWidget)
			parent = parent.GetParent();
		_widget = parent as OverlayWidget;
	}

	public override void _Process(double delta)
	{
		_texture = _drawn?.Invoke();
		// There is nothing to cut without a picture.
		Visible = _widget?.IsSelected == true && _texture is { Enabled: true, SettingsOpen: > 0, Sliced: true }
			&& EditMode.Editing
			&& _texture.ImageSize != Vector2.Zero;
		if (!Visible)
			return;

		_borders = _texture.Slice.Fitted(_texture.ImageSize, Size);
		QueueRedraw();
	}

	private WidgetDrag DragAt(Vector2 mouse)
	{
		// Kept for the whole drag: the box may move or go, as a chat message does.
		Transform2D toLocal = GetGlobalTransform().AffineInverse();
		Vector2 start = toLocal * mouse;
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
		NineSliceStyle style = _texture.Slice;
		float scale = style.ImageScale;
		float most = Along(grabbed, _texture.ImageSize);
		// Moving right or down thickens the left and top borders, and thins the others.
		float inward = grabbed >= 2 ? -1 : 1;
		// From where the line is drawn, which is less than the setting if it was shrunk to fit,
		// so the line doesn't jump.
		int drawn = Mathf.RoundToInt(_borders[grabbed]);
		int saved = style.Get(Properties[grabbed]).AsInt32();
		return new SettingDrag(_widget, style, Properties[grabbed], saved,
			position => Mathf.Clamp(Mathf.RoundToInt(
				drawn + inward * (Along(grabbed, toLocal * position) - Along(grabbed, start)) / scale),
				0, Mathf.RoundToInt(most)));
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
		float border = _borders[side] * _texture.Slice.ImageScale;
		float length = Along(side, Size);
		// From the far edge for right and bottom.
		return Mathf.Clamp(side >= 2 ? length - border : border, 0, length);
	}

	private static float Along(int side, Vector2 point) => side % 2 == 0 ? point.X : point.Y;

	// How much the screen magnifies us, never zero.
	private Vector2 Scale2() => GetGlobalTransform().Scale.Abs().Max(new Vector2(0.01f, 0.01f));
}
