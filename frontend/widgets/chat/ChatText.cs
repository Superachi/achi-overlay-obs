using Godot;

// A message's text, with the sender's name in front of it when the two go side by side.
// The message, not the name, can be typed out letter by letter and bob.
public partial class ChatText : RichTextLabel
{
	// Letters a second, or 0 to show them all at once. As when the message arrived.
	private readonly float _typeSpeed;
	// Null without bobbing.
	private readonly BobEffect _bob;
	private double _age;
	// How many characters come before the message.
	private int _start;

	// Godot needs a constructor without parameters.
	public ChatText() { }

	public ChatText(ChatStyle style)
	{
		ThemeTypeVariation = "ChatText";
		FitContent = true;
		ScrollActive = false;
		SizeFlagsHorizontal = SizeFlags.ExpandFill;
		// Laid out whole from the start, so typing doesn't change the height.
		VisibleCharactersBehavior = TextServer.VisibleCharactersBehavior.CharsAfterShaping;

		_typeSpeed = style.TypewriterSpeed;
		if (style.BobHeight > 0)
		{
			// With the typewriter, each letter hops as it appears.
			double delay = _typeSpeed > 0 ? 1 / _typeSpeed : style.BobDelay;
			_bob = new BobEffect
			{
				Height = style.BobHeight,
				Delay = delay,
				HopSeconds = 1 / style.BobSpeed
			};
		}
	}

	public override void _Process(double delta)
	{
		_age += delta;
		if (_bob is not null)
			_bob.Age = _age;

		Type();
	}

	// Added as plain text: what viewers type must not be read as BBCode.
	// A null name leaves the name out. Only call once in the tree.
	public void ShowMessage(string text, string name = null, Color nameColor = default,
		Font nameFont = null, int nameSize = 0)
	{
		Clear();

		if (name is not null)
		{
			PushFont(nameFont, nameSize);
			PushColor(nameColor);
			AddText(name);
			Pop();
			Pop();
			AddText(" ");
		}

		_start = GetTotalCharacterCount();
		if (_bob is not null)
			PushCustomfx(_bob, []);

		AddText(text);
		if (_bob is not null)
			Pop();

		// At once, so the whole text never shows first.
		Type();
	}

	// Shows as much of the message as has been typed by now. -1 is everything.
	private void Type()
	{
		if (_typeSpeed <= 0)
			return;

		int shown = _start + (int)(_age * _typeSpeed);
		VisibleCharacters = shown < GetTotalCharacterCount() ? shown : -1;
	}
}
