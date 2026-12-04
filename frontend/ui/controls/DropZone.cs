using Godot;

// A panel with a dashed outline, for something files can be dropped on. It is grey,
// and while a file it takes is over it, its edges move in and it turns purple.
public partial class DropZone : PanelContainer
{
	private const float Dash = 6;
	// An even number of pixels, so every side covers whole ones and looks as thick.
	private const float Width = 2;
	// How far each edge moves in while hovered.
	private const float Squeeze = 4;
	private const float Speed = 18;

	// 0 is at rest, 1 is fully hovered.
	private readonly SmoothValue _hover = new(Speed);

	public DropZone()
	{
		// Margins and the outline's colour are in theme.tres.
		ThemeTypeVariation = "DropZone";
	}

	// Whether a file that can be dropped here is over us.
	public bool Hovered { get; set; }

	// What has the outline's colour, now and while hovered.
	public CanvasItem[] Tinted { get; set; } = [];

	public override void _Process(double delta)
	{
		_hover.Target = Hovered ? 1 : 0;
		_hover.Update(delta);

		foreach (CanvasItem item in Tinted)
			item.SelfModulate = CurrentColor();

		QueueRedraw();
	}

	// Style boxes can't be dashed, so the outline is drawn here.
	public override void _Draw()
	{
		Color color = CurrentColor();
		// Inside our own area, so no line is cut off.
		// Whole pixels, so the lines stay as thick while they move. Only they move:
		// scaling would distort them.
		float inset = Mathf.Round(Squeeze * _hover.Current);
		var area = new Rect2(Vector2.Zero, Size.Floor()).Grow(-Width / 2 - inset);
		Vector2 topRight = new(area.End.X, area.Position.Y);
		Vector2 bottomLeft = new(area.Position.X, area.End.Y);

		DrawDashedLine(area.Position, topRight, color, Width, Dash);
		DrawDashedLine(topRight, area.End, color, Width, Dash);
		DrawDashedLine(area.End, bottomLeft, color, Width, Dash);
		DrawDashedLine(bottomLeft, area.Position, color, Width, Dash);
	}

	private Color CurrentColor()
	{
		return GetThemeColor("outline", "DropZone").Lerp(Palette.Accent, _hover.Current);
	}
}
