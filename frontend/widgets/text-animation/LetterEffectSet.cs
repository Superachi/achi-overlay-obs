using Godot;

// One of each letter effect for one TextAnimation, to push onto a RichTextLabel around
// the text that has to move. Push it as often as needed: each stretch counts its
// letters from 0. Use a set of its own for text of another size.
public class LetterEffectSet
{
	private readonly TextAnimation _animation;
	// None until the first Push with an effect on: most text never moves, and a chat
	// has many labels.
	private LetterEffect[] _effects = [];
	private double _age;

	// Without an animation the set does nothing.
	public LetterEffectSet(TextAnimation animation)
	{
		_animation = animation;
	}

	// Whether any effect is on.
	public bool Any => _animation?.Any ?? false;

	// Whether the text needs a smooth font, see SmoothFont.
	public bool Smooth => Any && _animation.Smooth;

	// Seconds the text has been there. Set every frame.
	public double Age
	{
		set
		{
			_age = value;
			foreach (LetterEffect effect in _effects)
				effect.Age = value;
		}
	}

	// Back to the start, from the first letter.
	public void Restart()
	{
		_age = 0;
		foreach (LetterEffect effect in _effects)
			effect.Restart();
	}

	private LetterEffect[] Create()
	{
		LetterEffect[] effects = [new HopEffect(_animation), new WiggleEffect(_animation),
			new BulgeEffect(_animation), new ShakeEffect(_animation),
			new WobbleEffect(_animation), new ColourShiftEffect(_animation)];
		foreach (LetterEffect effect in effects)
			effect.Age = _age;

		return effects;
	}

	// count is the letters in the longest stretch pushed. End each Push with a Pop.
	public void Push(RichTextLabel label, int count, int fontSize)
	{
		if (!Any)
			return;

		if (_effects.Length == 0)
			_effects = Create();

		foreach (LetterEffect effect in _effects)
		{
			effect.FontSize = fontSize;
			effect.Count = count;
			label.PushCustomfx(effect, []);
		}
	}

	public void Pop(RichTextLabel label)
	{
		if (!Any)
			return;

		foreach (LetterEffect _ in _effects)
			label.Pop();
	}
}
