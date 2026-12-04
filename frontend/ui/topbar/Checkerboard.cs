using Godot;

// Squares in two alternating colours over its whole area. Clicks go through it.
public partial class Checkerboard : Control
{
	public static readonly Color DefaultColor1 = new(0.7f, 0.7f, 0.7f);
	public static readonly Color DefaultColor2 = new(0.3f, 0.3f, 0.3f);

	private int _square = 1;
	private Color _color1 = DefaultColor1;
	private Color _color2 = DefaultColor2;

	public Checkerboard() => MouseFilter = MouseFilterEnum.Ignore;

	// The side of one square.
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
		for (int column = 0; column * Square < Size.X; column++)
		{
			for (int row = 0; row * Square < Size.Y; row++)
			{
				var square = new Rect2(column * Square, row * Square, Square, Square);
				DrawRect(square, (column + row) % 2 == 0 ? Color1 : Color2);
			}
		}
	}
}
