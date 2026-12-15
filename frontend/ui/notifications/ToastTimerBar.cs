using System;
using Godot;

// A thin bar along the bottom of a pop-up that shrinks as its time runs out.
public partial class ToastTimerBar : Control
{
	private const float Height = 3;

	private readonly Func<float> _left;
	private readonly Color _color;

	// Godot needs a constructor without parameters.
	public ToastTimerBar() { }

	// left gives what remains, from 1 down to 0.
	public ToastTimerBar(Func<float> left, Color color)
	{
		_left = left;
		_color = color;
		CustomMinimumSize = new Vector2(0, Height);
		MouseFilter = MouseFilterEnum.Ignore;
	}

	public override void _Process(double delta) => QueueRedraw();

	public override void _Draw()
	{
		DrawRect(new Rect2(Vector2.Zero, Size), new Color(1, 1, 1, 0.1f));
		DrawRect(new Rect2(0, 0, Size.X * Mathf.Clamp(_left(), 0, 1), Size.Y), _color);
	}
}
