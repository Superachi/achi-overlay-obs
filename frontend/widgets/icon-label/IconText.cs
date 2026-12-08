using Godot;

// Where the icon sits, compared to the text. Saved as a number: don't reorder.
public enum IconSide { Left, Right, Above, Below }

// An icon next to a line (or lines) of text, centred on each other. Its minimum size is
// what both need. What is empty or switched off takes no room. Anything with text and
// an icon can use it.
// Spec: https://github.com/Superachi/achi-overlay-obs/issues/16
public partial class IconText : BoxContainer
{
	private readonly TextStyle _style;
	private readonly TextAnimation _animation;
	private readonly StyledLabel _label;
	private IconSide _side;
	private bool _showIcon = true;
	// What the label's size was last worked out for.
	private (string Text, int Style, bool Smooth) _sizedFor;

	// Godot needs a constructor without parameters.
	public IconText() : this(new TextStyle()) { }

	// Given a TextAnimation, the letters are animated.
	public IconText(TextStyle style, TextAnimation animation = null)
	{
		_style = style;
		_animation = animation;
		// Lines stay as typed: the box grows instead of wrapping them.
		_label = new StyledLabel(style, animation) { AutowrapMode = TextServer.AutowrapMode.Off };

		MouseFilter = MouseFilterEnum.Ignore;
		Alignment = AlignmentMode.Center;
		AddChild(Icon);
		AddChild(_label);
		Arrange();
		Refresh();
	}

	public IconView Icon { get; } = new();

	public IconSide Side
	{
		get => _side;
		set { _side = value; Arrange(); Refresh(); }
	}

	public int Spacing
	{
		get => GetThemeConstant("separation");
		set => AddThemeConstantOverride("separation", value);
	}

	public bool ShowIcon
	{
		get => _showIcon;
		set { _showIcon = value; Refresh(); }
	}

	public string Text
	{
		get => _label.Value;
		set { _label.Value = value; Refresh(); }
	}

	// Undo and redo change the style without telling us.
	public override void _Process(double delta)
	{
		Refresh();
	}

	// Brings the sizes up to date, for a caller that needs the minimum size right away.
	public void Refresh()
	{
		Icon.Visible = _showIcon && Icon.HasImage;
		_label.Visible = _label.Value != "";
		Align();

		// Animated letters use another font, which can differ in width.
		bool smooth = _animation is { Any: true, Smooth: true };
		(string, int, bool) wanted = (_label.Value, _style.Signature(), smooth);
		if (_sizedFor == wanted)
			return;

		_sizedFor = wanted;
		// The label is a RichTextLabel, which doesn't say how wide its text is.
		Vector2 text = _style.CreateFont(smooth).GetMultilineStringSize(
			_label.Value, HorizontalAlignment.Left, -1, _style.Size);
		// With a little room, which grows with the letters, for slanted ones.
		_label.CustomMinimumSize = (text + new Vector2(_style.Size * 0.1f, 0)).Ceil();
	}

	// Several lines hug the icon, and are centred under or above it. Without an icon
	// they are left aligned, wherever it would have been.
	private void Align()
	{
		HorizontalAlignment wanted = !Icon.Visible ? HorizontalAlignment.Left : _side switch
		{
			IconSide.Left => HorizontalAlignment.Left,
			IconSide.Right => HorizontalAlignment.Right,
			_ => HorizontalAlignment.Center,
		};

		if (_label.HorizontalAlignment != wanted)
			_label.HorizontalAlignment = wanted;
	}

	private void Arrange()
	{
		Vertical = _side is IconSide.Above or IconSide.Below;
		MoveChild(Icon, _side is IconSide.Left or IconSide.Above ? 0 : 1);

		foreach (Control part in new Control[] { Icon, _label })
		{
			part.SizeFlagsHorizontal = SizeFlags.ShrinkCenter;
			part.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		}
	}
}
