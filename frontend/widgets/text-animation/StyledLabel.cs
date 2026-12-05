using Godot;

// A text that can have looping letter animations. Gives it a TextAnimation and it wraps
// its text in the effects; switching an effect on or off needs no new text.
public partial class StyledLabel : RichTextLabel
{
	private readonly TextAnimation _animation;
	private readonly LetterEffect[] _effects;
	private string _text = "";
	private double _age;

	// Godot needs a constructor without parameters.
	public StyledLabel() { }

	public StyledLabel(TextAnimation animation)
	{
		_animation = animation;
		_effects = [new HopEffect(animation), new WiggleEffect(animation),
			new BulgeEffect(animation)];

		FitContent = true;
		// Or hops and outlines are cut off at the edges.
		ClipContents = false;
		ScrollActive = false;
		MouseFilter = MouseFilterEnum.Ignore;
		HorizontalAlignment = HorizontalAlignment.Center;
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
	}

	// Added as plain text, never read as BBCode. Does nothing if it is already shown.
	public void SetLabelText(string text)
	{
		if (text == _text)
			return;

		_text = text;
		Rebuild();
	}

	// The text again, for when the font size changes.
	public void Rebuild()
	{
		Clear();
		int size = GetThemeFontSize("normal_font_size");
		int count = _text.Length;
		foreach (LetterEffect effect in _effects)
		{
			effect.FontSize = size;
			effect.Count = count;
			PushCustomfx(effect, []);
		}

		AddText(_text);
		foreach (LetterEffect effect in _effects)
			Pop();
	}
}
