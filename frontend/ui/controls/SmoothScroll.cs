using Godot;

// A ScrollContainer that glides when the mouse wheel is used. Dragging the
// scrollbar works as Godot does it.
public partial class SmoothScroll : ScrollContainer
{
	// How far one notch of the wheel goes.
	private const float NotchPixels = 70;
	private const float GlideSpeed = 15;
	// Between the content and the scrollbar.
	private const int BarGap = 8;

	private readonly SmoothValue _scroll = new(GlideSpeed);
	// What we last set, to notice when something else scrolls.
	private int _applied;
	private bool _gliding;

	// Runs before the container's own handling, which accepting then skips.
	public override void _GuiInput(InputEvent @event)
	{
		if (@event is not InputEventMouseButton { Pressed: true } click)
			return;

		float direction;
		if (click.ButtonIndex == MouseButton.WheelUp)
			direction = -1;
		else if (click.ButtonIndex == MouseButton.WheelDown)
			direction = 1;
		else
			return;

		if (!_gliding)
		{
			_scroll.Jump(ScrollVertical);
			_applied = ScrollVertical;
			_gliding = true;
		}

		VScrollBar bar = GetVScrollBar();
		// Touchpads send parts of a notch.
		float notches = click.Factor > 0 ? click.Factor : 1;
		_scroll.Target = Mathf.Clamp(_scroll.Target + direction * notches * NotchPixels,
			0, (float)(bar.MaxValue - bar.Page));

		AcceptEvent();
	}

	public override void _Process(double delta)
	{
		if (!_gliding)
			return;

		// The scrollbar was dragged, so let go.
		if (ScrollVertical != _applied)
		{
			_gliding = false;
			return;
		}

		float current = _scroll.Update(delta);
		ScrollVertical = Mathf.RoundToInt(current);
		_applied = ScrollVertical;
		_gliding = current != _scroll.Target;
	}

	// Adds the content, kept clear of the scrollbar while there is one.
	public void AddPadded(Control content)
	{
		var padded = new MarginContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
		padded.AddChild(content);

		VScrollBar bar = GetVScrollBar();
		void Apply() => padded.AddThemeConstantOverride("margin_right", bar.Visible ? BarGap : 0);
		bar.VisibilityChanged += Apply;
		Apply();
		AddChild(padded);
	}
}
