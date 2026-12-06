using Godot;

// A Surface drawn from a RectangleStyle (issue #43): the style says whether the box is a
// colour or an image, and which colours and corners go with it.
public partial class Surface
{
	private RectangleStyle _rectangle;
	// The colours over a picture, when the style has them.
	private SurfaceStyle _tint;

	public Surface(RectangleStyle rectangle) : this(rectangle.Colours)
	{
		_rectangle = rectangle;
		_tint = rectangle.Tint;
		Mask = rectangle.Mask;
	}

	// The picture only while the style is in texture mode.
	private void SyncRectangle()
	{
		if (_rectangle == null)
			return;

		TextureStyle wanted = _rectangle.Textured ? _rectangle.Picture : null;
		if (Picture != wanted)
			Picture = wanted;
	}
}
