using System.Linq;
using Godot;

// Plain text in a TextStyle. Follows the style as it changes, also by undo and redo.
// The text is added as it is, never read as BBCode. Given a TextAnimation, its letters
// are animated; switching an effect on or off needs no new text.
// With every effect off it is drawn as a plain one.
public partial class StyledLabel : RichTextLabel
{
	private readonly TextStyle _style;
	private readonly TextAnimation _animation;
	private readonly TextLines[] _lines;
	private readonly LetterEffect[] _effects = [];
	private double _age;
	private string _value = "";
	// What the label was last built for.
	private int _shown;
	private bool _built;
	private bool _animate = true;

	private bool Animated => Animate && HasEffects;
	// Also while the effects are held off, so the font doesn't change when they start.
	private bool Smooth => HasEffects && _animation.Smooth;
	private bool HasEffects => _animation?.Any ?? false;

	// Godot needs a constructor without parameters.
	public StyledLabel() : this(new TextStyle()) { }

	public StyledLabel(TextStyle style, TextAnimation animation = null)
	{
		_animation = animation;
		if (animation != null)
			_effects = [new HopEffect(animation), new WiggleEffect(animation),
				new BulgeEffect(animation), new ShakeEffect(animation),
				new WobbleEffect(animation), new ColourShiftEffect(animation)];

		_style = style;
		BbcodeEnabled = false;
		ScrollActive = false;
		// Or an outline is cut off at the edges.
		ClipContents = false;
		MouseFilter = MouseFilterEnum.Ignore;

		_lines = [new TextLines(this, style, true), new TextLines(this, style, false)];
		foreach (TextLines lines in _lines)
			AddChild(lines);
		// The lines follow whatever redraws the text, such as another width or alignment.
		Draw += RedrawLines;
	}

	// False holds the effects off, without changing their settings.
	public bool Animate
	{
		get => _animate;
		set
		{
			if (_animate == value)
				return;

			_animate = value;
			Rebuild();
		}
	}

	// The text shown.
	public string Value
	{
		get => _value;
		set
		{
			_value = value ?? "";
			Rebuild();
		}
	}

	public override void _Ready()
	{
		Rebuild();
	}

	public override void _Process(double delta)
	{
		_age += delta;
		foreach (LetterEffect effect in _effects)
			effect.Age = _age;

		// Only the look: a new Value rebuilds by itself.
		if (!_built || Look() != _shown)
			Rebuild();
	}

	// Starts the effects over, from the first letter.
	public void RestartAnimation()
	{
		_age = 0;
		foreach (LetterEffect effect in _effects)
			effect.Restart();
	}

	// Changes whenever the label must be built again.
	private int Look() => System.HashCode.Combine(_style.Signature(), Animated, Smooth);

	private void Rebuild()
	{
		_shown = Look();
		_built = true;

		_style.Apply(this, smooth: Smooth);
		Clear();
		LetterEffect[] effects = Animated ? _effects : [];
		// Characters, as the effects count them: an emoji is one, though two in Length.
		int count = _value.EnumerateRunes().Count();
		foreach (LetterEffect effect in effects)
		{
			effect.FontSize = _style.Size;
			effect.Count = count;
			PushCustomfx(effect, []);
		}

		AddText(_value);
		foreach (LetterEffect effect in effects)
			Pop();

		RedrawLines();
	}

	private void RedrawLines()
	{
		foreach (TextLines lines in _lines)
			lines.QueueRedraw();
	}
}
