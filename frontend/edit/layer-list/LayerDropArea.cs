using System;
using System.Linq;
using Godot;

// Covers the list while one of its rows is being dragged: it shows with a line where
// the row would land, takes the drop, and scrolls the list near its top and bottom.
// Escape, a right click or releasing elsewhere changes nothing.
public partial class LayerDropArea : Control
{
	private const float ScrollZone = 30;
	private const float ScrollSpeed = 400;
	private const float LineWidth = 2;

	private readonly ScrollContainer _scroll;
	// The rows, in the order shown.
	private readonly VBoxContainer _rows;
	// Gets the dragged widget, and how many rows are above where it lands.
	private readonly Action<OverlayWidget, int> _dropped;
	private bool _dragging;
	// Parts of a pixel not yet scrolled.
	private float _scrolled;

	// Godot needs a constructor without parameters.
	public LayerDropArea() { }

	public LayerDropArea(ScrollContainer scroll, VBoxContainer rows, Action<OverlayWidget, int> dropped)
	{
		_scroll = scroll;
		_rows = rows;
		_dropped = dropped;
		// Clicks go through until a row is dragged.
		MouseFilter = MouseFilterEnum.Ignore;
	}

	public override void _Notification(int what)
	{
		if (what == NotificationDragBegin)
			_dragging = IsRow(GetViewport().GuiGetDragData());
		else if (what == NotificationDragEnd)
			_dragging = false;
		else
			return;

		MouseFilter = _dragging ? MouseFilterEnum.Stop : MouseFilterEnum.Ignore;
		QueueRedraw();
	}

	public override void _Input(InputEvent @event)
	{
		if (!_dragging || !(@event.IsActionPressed("ui_cancel")
			|| @event is InputEventMouseButton { ButtonIndex: MouseButton.Right, Pressed: true }))
			return;

		GetViewport().GuiCancelDrag();
		GetViewport().SetInputAsHandled();
	}

	public override void _Process(double delta)
	{
		if (!_dragging)
			return;

		ScrollNearEnds((float)delta);
		QueueRedraw();
	}

	public override bool _CanDropData(Vector2 atPosition, Variant data) => IsRow(data);

	public override void _DropData(Vector2 atPosition, Variant data)
	{
		_dropped((OverlayWidget)data.AsGodotObject(), Slot(GlobalPosition.Y + atPosition.Y));
	}

	public override void _Draw()
	{
		if (!_dragging || !GetGlobalRect().HasPoint(GetGlobalMousePosition()))
			return;

		Control[] rows = Rows();
		if (rows.Length == 0)
			return;

		// In the gap above the row it would go before, or below the last.
		int slot = Slot(GetGlobalMousePosition().Y);
		float gap = _rows.GetThemeConstant("separation") / 2f;
		float y = slot < rows.Length
			? rows[slot].GlobalPosition.Y - gap
			: rows[^1].GetGlobalRect().End.Y + gap;
		Rect2 list = _scroll.GetGlobalRect();
		y = Mathf.Clamp(y, list.Position.Y, list.End.Y) - GlobalPosition.Y;

		float left = list.Position.X - GlobalPosition.X;
		DrawLine(new Vector2(left, y), new Vector2(left + list.Size.X, y), Palette.Accent, LineWidth);
	}

	private bool IsRow(Variant data)
	{
		return data.VariantType == Variant.Type.Object && data.AsGodotObject() is OverlayWidget widget
			&& Rows().Cast<LayerRow>().Any(row => row.Widget == widget);
	}

	private Control[] Rows() => _rows.GetChildren().OfType<LayerRow>().ToArray<Control>();

	// How many rows have their middle above that height.
	private int Slot(float y) => Rows().Count(row => row.GetGlobalRect().GetCenter().Y < y);

	private void ScrollNearEnds(float delta)
	{
		Vector2 mouse = GetGlobalMousePosition();
		Rect2 list = _scroll.GetGlobalRect();
		if (!GetGlobalRect().HasPoint(mouse))
			return;

		float direction = mouse.Y < list.Position.Y + ScrollZone ? -1
			: mouse.Y > list.End.Y - ScrollZone ? 1 : 0;
		_scrolled = direction == 0 ? 0 : _scrolled + direction * ScrollSpeed * delta;
		int pixels = (int)_scrolled;
		_scrolled -= pixels;
		_scroll.ScrollVertical += pixels;
	}
}
