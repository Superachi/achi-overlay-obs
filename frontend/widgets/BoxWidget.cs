using Godot;

// A widget whose box has a width and height of its own, apart from its scale.
// Its children should follow the size, by anchors or in OnResized.
public abstract partial class BoxWidget : OverlayWidget
{
	// The limits of what edit mode can set.
	public const float MinSide = 50;
	public const float MaxWidth = 1920;
	public const float MaxHeight = 1080;

	private float _width;
	private float _height;

	// The size a new widget of this kind has, which is also what reset gives.
	public Vector2 DefaultSize { get; }

	protected BoxWidget(float width, float height)
	{
		DefaultSize = new Vector2(width, height);
		_width = width;
		_height = height;
		Size = DefaultSize;
	}

	public float Width
	{
		get => _width;
		set { _width = value; ApplySize(); }
	}

	public float Height
	{
		get => _height;
		set { _height = value; ApplySize(); }
	}

	// The least a side can be, in pixels: dragging and the Width and Height fields stop here.
	// A kind that is fine thin, such as a line, overrides it.
	public virtual float SmallestSide => MinSide;

	// Whether edit mode shows handles to drag the edges. The Width and Height
	// fields are there either way.
	public virtual bool CanResize => true;

	// A box of this size, such as a picture's, made to be one this widget can have: scaled
	// down, keeping its proportions, to fit the canvas and the largest box.
	public Vector2 FittingSize(Vector2 size)
	{
		Vector2 canvas = GetViewport().GetVisibleRect().Size / Scale;
		var most = new Vector2(Mathf.Min(canvas.X, MaxWidth), Mathf.Min(canvas.Y, MaxHeight));
		float fit = Mathf.Min(1, Mathf.Min(most.X / size.X, most.Y / size.Y));
		return (size * fit).Round().Clamp(Vector2.One * SmallestSide, new Vector2(MaxWidth, MaxHeight));
	}

	// For what doesn't follow the size by itself. Can be called before _Ready.
	protected virtual void OnResized() { }

	public override WidgetProperty[] Properties(WidgetActions actions)
	{
		return [.. base.Properties(actions), .. actions.SizeProperties(this)];
	}

	public override void Load(ConfigFile file)
	{
		base.Load(file);

		string section = Name;
		Width = file.GetValue(section, "width", Width).AsSingle();
		Height = file.GetValue(section, "height", Height).AsSingle();
	}

	public override void Save(ConfigFile file)
	{
		base.Save(file);

		string section = Name;
		file.SetValue(section, "width", Width);
		file.SetValue(section, "height", Height);
	}

	private void ApplySize()
	{
		Size = new Vector2(_width, _height);
		OnResized();
	}
}
