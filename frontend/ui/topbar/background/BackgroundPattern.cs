using Godot;

// Squares or diagonal stripes in two alternating colours over its whole area.
// Clicks go through it.
public partial class BackgroundPattern : Control
{
	private PatternStyle _style;
	private int _square = 1;
	private Color _color1;
	private Color _color2;

	public BackgroundPattern() => MouseFilter = MouseFilterEnum.Ignore;

	public PatternStyle Style
	{
		get => _style;
		set
		{
			_style = value;
			QueueRedraw();
		}
	}

	// The side of one square, or the width of one stripe measured across the screen.
	public int Square
	{
		get => _square;
		set
		{
			_square = value;
			QueueRedraw();
		}
	}

	public Color Color1
	{
		get => _color1;
		set
		{
			_color1 = value;
			QueueRedraw();
		}
	}

	public Color Color2
	{
		get => _color2;
		set
		{
			_color2 = value;
			QueueRedraw();
		}
	}

	public override void _Draw()
	{
		if (Style == PatternStyle.DiagonalLines)
			DrawStripes();
		else
			DrawSquares();
	}

	private void DrawSquares()
	{
		for (int column = 0; column * Square < Size.X; column++)
		{
			for (int row = 0; row * Square < Size.Y; row++)
			{
				var square = new Rect2(column * Square, row * Square, Square, Square);
				DrawRect(square, (column + row) % 2 == 0 ? Color1 : Color2);
			}
		}
	}

	// Leaning like a /. They lie side by side, so with see-through colours none
	// shows through another. What falls outside the screen is not seen.
	private void DrawStripes()
	{
		float lean = Size.Y;
		for (int stripe = 0; stripe * Square < Size.X + lean; stripe++)
		{
			float left = stripe * Square;
			DrawColoredPolygon([
				new Vector2(left, 0), new Vector2(left + Square, 0),
				new Vector2(left + Square - lean, Size.Y), new Vector2(left - lean, Size.Y),
			], stripe % 2 == 0 ? Color1 : Color2);
		}
	}
}
