using Godot;

// An emote as one letter of a RichTextLabel, added with AddImage (issue #27). Text
// effects don't reach images, so it draws itself: moved by a bob, or as a made-up letter
// while the text is being decoded. The label has to redraw for a change to show.
public partial class EmoteLetter : Texture2D
{
	private readonly EmotePicture _picture;

	// In pixels, from its place in the text.
	public Vector2 Offset { get; set; }
	// Shown instead of the picture, unless 0.
	public char Standing { get; set; }
	// How the made-up letter looks.
	public Font Font { get; set; }
	public int FontSize { get; set; }
	public Color Color { get; set; }
	public int OutlineSize { get; set; }
	public Color OutlineColor { get; set; }

	// Godot needs a constructor without parameters.
	public EmoteLetter() { }

	public EmoteLetter(EmotePicture picture)
	{
		_picture = picture;
	}

	public override int _GetWidth() => _picture?.Texture.GetWidth() ?? 1;

	public override int _GetHeight() => _picture?.Texture.GetHeight() ?? 1;

	public override bool _HasAlpha() => true;

	public override void _DrawRect(Rid toCanvasItem, Rect2 rect, bool tile, Color modulate,
		bool transpose)
	{
		rect.Position += Offset;
		if (Standing == 0)
			_picture.Texture.DrawRect(toCanvasItem, rect, tile, modulate, transpose);
		else
			DrawStanding(toCanvasItem, rect, modulate);
	}

	// In the middle of the emote's place.
	private void DrawStanding(Rid toCanvasItem, Rect2 rect, Color modulate)
	{
		string letter = Standing.ToString();
		float width = Font.GetStringSize(letter, HorizontalAlignment.Left, -1, FontSize).X;
		float height = Font.GetHeight(FontSize);
		Vector2 at = rect.Position + new Vector2((rect.Size.X - width) / 2,
			(rect.Size.Y - height) / 2 + Font.GetAscent(FontSize));

		if (OutlineSize > 0)
			Font.DrawCharOutline(toCanvasItem, at, Standing, FontSize, OutlineSize,
				OutlineColor * modulate);
		Font.DrawChar(toCanvasItem, at, Standing, FontSize, Color * modulate);
	}

	// Keeps the emote's animation going.
	public void Animate()
	{
		_picture.Animate();
	}
}
