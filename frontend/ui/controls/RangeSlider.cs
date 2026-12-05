using System;
using Godot;

// A slider with two handles, which Godot doesn't have. Looks like an HSlider, by
// using its styles. A handle dragged past the other pushes it along.
// A drag previews and is applied on release.
public partial class RangeSlider : Control
{
	private const string Look = "HSlider";

	private enum Handle { None, Low, High }

	private readonly RangeProperty _range;
	private Handle _grabbed;
	private bool _dragging;
	private bool _hovered;
	// The range when the drag started, and where the mouse was.
	private Vector2 _start;
	private float _startX;
	private Vector2 _drawn;

	// Godot needs a constructor without parameters.
	public RangeSlider() { }

	public RangeSlider(RangeProperty range)
	{
		_range = range;
		MouseEntered += () => SetHovered(true);
		MouseExited += () => SetHovered(false);
	}

	private Texture2D Grabber => GetThemeIcon(
		_hovered || _dragging ? "grabber_highlight" : "grabber", Look);

	public override Vector2 _GetMinimumSize() => new(0, Grabber.GetHeight());

	// Follows changes made elsewhere.
	public override void _Process(double delta)
	{
		if (_range.Get() != _drawn)
			QueueRedraw();
	}

	public override void _Draw()
	{
		_drawn = _range.Get();
		float low = XOf(_drawn.X);
		float high = XOf(_drawn.Y);

		StyleBox track = GetThemeStylebox("slider", Look);
		float height = track.GetMinimumSize().Y;
		float top = (Size.Y - height) / 2;
		DrawStyleBox(track, new Rect2(0, top, Size.X, height));

		StyleBox between = GetThemeStylebox(
			_hovered || _dragging ? "grabber_area_highlight" : "grabber_area", Look);
		DrawStyleBox(between, new Rect2(low, top, high - low, height));

		Texture2D grabber = Grabber;
		foreach (float x in new[] { low, high })
			DrawTexture(grabber, new Vector2(x, Size.Y / 2) - grabber.GetSize() / 2);
	}

	public override void _GuiInput(InputEvent @event)
	{
		if (@event is InputEventMouseButton { ButtonIndex: MouseButton.Left } click)
		{
			if (click.Pressed)
				Grab(click.Position.X);
			else if (_dragging)
				Release();

			AcceptEvent();
		}
		else if (_dragging && @event is InputEventMouseMotion motion)
		{
			Drag(motion.Position.X);
			AcceptEvent();
		}
	}

	private void Grab(float x)
	{
		_dragging = true;
		_start = _range.Get();
		_startX = x;

		float low = XOf(_start.X);
		float high = XOf(_start.Y);
		// On two handles in one place, the first movement says which one is meant.
		if (_start.X == _start.Y && Math.Abs(x - low) <= Grabber.GetWidth() / 2f)
		{
			_grabbed = Handle.None;
			return;
		}

		_grabbed = x < (low + high) / 2 ? Handle.Low : Handle.High;
		Drag(x);
	}

	private void Drag(float x)
	{
		if (_grabbed == Handle.None)
		{
			if (x == _startX)
				return;

			_grabbed = x < _startX ? Handle.Low : Handle.High;
		}

		float value = ValueAt(x);
		Vector2 range = _range.Get();
		_range.Preview(_grabbed == Handle.Low
			? new Vector2(value, Math.Max(range.Y, value))
			: new Vector2(Math.Min(range.X, value), value));
		QueueRedraw();
	}

	// The whole drag becomes one change: back to the start, then set the result.
	private void Release()
	{
		_dragging = false;
		Vector2 result = _range.Get();
		if (result != _start)
		{
			_range.Preview(_start);
			_range.Set(result, false);
		}

		QueueRedraw();
	}

	private void SetHovered(bool hovered)
	{
		_hovered = hovered;
		QueueRedraw();
	}

	// The middle of a handle stays half its width from the ends, as in an HSlider.
	// Above 0 the scale is finer at the low end, as our other sliders are.
	private float XOf(double value)
	{
		double part = _range.Min > 0
			? Math.Log(value / _range.Min) / Math.Log(_range.Max / _range.Min)
			: (value - _range.Min) / (_range.Max - _range.Min);
		float handle = Grabber.GetWidth();
		return handle / 2 + (float)part * (Size.X - handle);
	}

	private float ValueAt(float x)
	{
		float handle = Grabber.GetWidth();
		double part = Math.Clamp((x - handle / 2) / (Size.X - handle), 0, 1);
		double value = _range.Min > 0
			? _range.Min * Math.Pow(_range.Max / _range.Min, part)
			: _range.Min + part * (_range.Max - _range.Min);
		return (float)Math.Clamp(Mathf.Snapped(value, _range.Step), _range.Min, _range.Max);
	}
}
