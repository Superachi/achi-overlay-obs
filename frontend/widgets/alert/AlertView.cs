using Godot;

// The image and text of an alert, laid out and centred in this node. Follows the
// settings every frame, so undo and redo show too.
public partial class AlertView : BoxContainer
{
	private const int Spacing = 12;

	private readonly AlertSettings _settings;
	private readonly TextStyle _style;
	private readonly IconView _icon = new();
	private readonly StyledLabel _label;
	private readonly AlertPart _image = new();
	private readonly AlertPart _text = new();

	// Godot needs a constructor without parameters.
	public AlertView() : this(new AlertSettings(), new TextStyle()) { }

	public AlertView(AlertSettings settings, TextStyle style)
	{
		_settings = settings;
		_style = style;
		_label = new StyledLabel(style, settings.Letters)
		{
			FitContent = true,
			HorizontalAlignment = HorizontalAlignment.Center,
		};

		MouseFilter = MouseFilterEnum.Ignore;
		Alignment = AlignmentMode.Center;
		// What is bigger than the box sticks out on both sides alike.
		GrowHorizontal = GrowDirection.Both;
		GrowVertical = GrowDirection.Both;
		AddThemeConstantOverride("separation", Spacing);
		_image.Mover.AddChild(_icon);
		_text.Mover.AddChild(_label);
		AddChild(_image);
		AddChild(_text);
	}

	// Whether a part is still coming in or leaving.
	public bool IsMoving => _image.IsMoving || _text.IsMoving;

	// The scale it ends up at on screen, which keeps an SVG sharp.
	public float ShownScale
	{
		set => _icon.ShownScale = value;
	}

	public override void _Ready()
	{
		Arrange();
	}

	public override void _Process(double delta)
	{
		Arrange();
	}

	// Shows an alert with this text, each part with its own motion.
	public void Enter(string text)
	{
		_label.Value = text;
		_label.RestartAnimation();
		Arrange();
		Visible = true;
		_image.Enter(_settings.ImageEnter);
		_text.Enter(_settings.TextEnter);
	}

	public void Leave()
	{
		_image.Leave(_settings.ImageExit);
		_text.Leave(_settings.TextExit);
	}

	// Gone at once.
	public void Clear()
	{
		_image.Stop();
		_text.Stop();
		Visible = false;
	}

	private void Arrange()
	{
		_icon.LongestSide = _settings.ImageSize;
		_icon.File = _settings.ImageFile;
		var side = (IconSide)_settings.ImagePosition;
		Vertical = side is IconSide.Above or IconSide.Below;
		MoveChild(_image, side is IconSide.Left or IconSide.Above ? 0 : 1);

		_image.Visible = _icon.HasImage;
		_text.Visible = _label.Value != "";
		Vector2 picture = _icon.CustomMinimumSize;
		_icon.Size = picture;
		_image.Fit(picture);
		FitText(_image.Visible && !Vertical ? picture.X + Spacing : 0);
	}

	// As wide as the text, wrapping where the box leaves less room than that.
	private void FitText(float taken)
	{
		// Animated letters use another font, which can differ in width.
		bool smooth = _settings.Letters is { Any: true, Smooth: true };
		Vector2 natural = _style.CreateFont(smooth).GetMultilineStringSize(
			_label.Value, HorizontalAlignment.Left, -1, _style.Size);
		// With a little room, which grows with the letters, for slanted ones.
		float width = Mathf.Min(Mathf.Ceil(natural.X + _style.Size * 0.1f), Mathf.Max(Size.X - taken, _style.Size));
		_label.Size = new Vector2(width, _label.Size.Y);
		var wanted = new Vector2(width, _label.GetContentHeight());
		_label.Size = wanted;
		_text.Fit(wanted);
	}
}
