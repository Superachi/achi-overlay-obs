using System;
using Godot;

// A small square of dots in a bottom right corner, to drag something bigger by.
// A container has to give it the whole area, or else anchor it in the corner.
public partial class ResizeGrip : Control
{
	private const float Side = 16;
	// How far left of the square's middle the dots are, to stay clear of the edge.
	private const float DotsShift = 4;

	// Where the dragged corner should now be on the screen.
	private readonly Action<Vector2> _dragged;
	// Told when a drag starts, or null.
	private readonly Action _pressed;
	// From the mouse to that corner while being dragged, or else null.
	private Vector2? _grabOffset;

	// Godot needs a constructor without parameters.
	public ResizeGrip() { }

	public ResizeGrip(Action<Vector2> dragged, Action pressed = null)
	{
		_dragged = dragged;
		_pressed = pressed;
		CustomMinimumSize = new Vector2(Side, Side);
		SizeFlagsHorizontal = SizeFlags.ShrinkEnd;
		SizeFlagsVertical = SizeFlags.ShrinkEnd;
		MouseDefaultCursorShape = CursorShape.Fdiagsize;
		AddChild(CreateDots());
	}

	public override void _GuiInput(InputEvent @event)
	{
		if (@event is InputEventMouseButton { ButtonIndex: MouseButton.Left } click)
		{
			// Our own corner is the panel's corner.
			_grabOffset = click.Pressed ? GlobalPosition + Size - click.GlobalPosition : null;
			if (click.Pressed)
				_pressed?.Invoke();
		}
		else if (@event is InputEventMouseMotion motion && _grabOffset is Vector2 offset)
		{
			// A release we never got, such as after another program took over.
			if (!motion.ButtonMask.HasFlag(MouseButtonMask.Left))
				_grabOffset = null;
			else
				_dragged(motion.GlobalPosition + offset);
		}
	}

	// See-through white, and leaves the mouse to us.
	private static TextureRect CreateDots()
	{
		var dots = new TextureRect
		{
			Texture = Icons.Load("grip"),
			StretchMode = TextureRect.StretchModeEnum.KeepCentered,
			MouseFilter = MouseFilterEnum.Ignore,
			Modulate = new Color(1, 1, 1, 0.3f),
		};
		dots.SetAnchorsPreset(LayoutPreset.FullRect);
		dots.OffsetLeft = -DotsShift;
		dots.OffsetRight = -DotsShift;
		return dots;
	}
}
