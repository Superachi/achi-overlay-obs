using Godot;

// The line around the selected widget. Traced by two lines at once: one from the top
// left going right then down, one from the bottom right going left then up.
// A child of the SelectionBox, filling it.
public partial class SelectionOutline : Control
{
	private const float Width = 2;
	private const float TraceSpeed = 20;
	private const float RetractSpeed = 35;

	// How much of its half each line has covered, from 0 to 1.
	private readonly SmoothValue _traced = new(TraceSpeed);

	public override void _Ready()
	{
		// Clicks go through to what is behind us.
		MouseFilter = MouseFilterEnum.Ignore;
		SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
	}

	// Close enough for what follows to start, without waiting out the slow end.
	public bool IsNearlyTraced => _traced.Current >= 0.95f;

	// Whether nothing is left after retracting.
	public bool IsGone => _traced.Current == 0 && _traced.Target == 0;

	public void Trace()
	{
		_traced.Target = 1;
	}

	// The lines go back to where they started, from wherever they got to.
	public void Retract()
	{
		_traced.Speed = RetractSpeed;
		_traced.Target = 0;
	}

	public override void _Process(double delta)
	{
		if (_traced.Current == _traced.Target)
			return;

		_traced.Update(delta);
		QueueRedraw();
	}

	public override void _Draw()
	{
		// One length for the whole path, so the pace holds around the corner.
		float length = (Size.X + Size.Y) * _traced.Current;
		float across = Mathf.Min(length, Size.X);
		float along = Mathf.Max(0, length - Size.X);

		// Top, then right.
		Line(0, 0, across, Width);
		Line(Size.X - Width, 0, Width, along);
		// Bottom, then left.
		Line(Size.X - across, Size.Y - Width, across, Width);
		Line(0, Size.Y - along, Width, along);
	}

	private void Line(float x, float y, float width, float height)
	{
		if (width > 0 && height > 0)
			DrawRect(new Rect2(x, y, width, height), Palette.Accent);
	}
}
