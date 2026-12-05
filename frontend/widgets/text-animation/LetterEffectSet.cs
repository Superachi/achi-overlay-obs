using Godot;

// One of each letter effect for one TextAnimation, to push onto a RichTextLabel around
// the text that has to move. Push it as often as needed: each stretch counts its
// letters from 0. Use a set of its own for text of another size.
public class LetterEffectSet
{
	private readonly TextAnimation _animation;
	private readonly LetterEffect[] _effects = [];

	// Without an animation the set does nothing.
	public LetterEffectSet(TextAnimation animation)
	{
		_animation = animation;
		if (animation != null)
			_effects = [new HopEffect(animation), new WiggleEffect(animation),
				new BulgeEffect(animation), new ShakeEffect(animation),
				new WobbleEffect(animation), new ColourShiftEffect(animation)];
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
			foreach (LetterEffect effect in _effects)
				effect.Age = value;
		}
	}

	// Back to the start, from the first letter.
	public void Restart()
	{
		foreach (LetterEffect effect in _effects)
			effect.Restart();
	}

	// count is the letters in the longest stretch pushed. End each Push with a Pop.
	public void Push(RichTextLabel label, int count, int fontSize)
	{
		if (!Any)
			return;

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
