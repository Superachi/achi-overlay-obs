using System.Linq;
using Godot;

// The sender's name on a line of its own above the message, with the chat's letter
// animations. A long name is cut off instead of making the card wider than the widget.
// Not a container, so the label inside can't ask for more width.
public partial class ChatName : Control
{
	private const string Ellipsis = "…";

	// Or an outline is cut off at the edges.
	private readonly RichTextLabel _label = new()
	{
		ThemeTypeVariation = "ChatText",
		ClipContents = false,
		ScrollActive = false,
		AutowrapMode = TextServer.AutowrapMode.Off,
		MouseFilter = MouseFilterEnum.Ignore,
	};
	private readonly ChatStyle _style;
	private readonly LetterEffectSet _effects;
	private string _name = "";
	private double _age;

	// Godot needs a constructor without parameters.
	public ChatName() { }

	public ChatName(ChatStyle style)
	{
		_style = style;
		_effects = new LetterEffectSet(style.NameLetters);
		MouseFilter = MouseFilterEnum.Ignore;
		AddChild(_label);
		_label.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
		Resized += Build;
	}

	public HorizontalAlignment Alignment
	{
		set => _label.HorizontalAlignment = value;
	}

	// Call once in the tree, and again after the name's style changes.
	public void ShowName(string name, Color colour)
	{
		_name = name;
		TextStyle text = _style.NameText;
		ChatCard.ShowText(_label, text, colour, _effects.Smooth);
		CustomMinimumSize = new Vector2(0, text.CreateFont(_effects.Smooth).GetHeight(text.Size));
		Build();
	}

	public override void _Process(double delta)
	{
		_age += delta;
		_effects.Age = _age;
	}

	private void Build()
	{
		string shown = Fitting();
		_label.Clear();
		_effects.Push(_label, shown.EnumerateRunes().Count(), _style.NameText.Size);
		_label.AddText(shown);
		_effects.Pop(_label);
	}

	// The name, or as much of it as fits with an ellipsis after it.
	private string Fitting()
	{
		TextStyle text = _style.NameText;
		Font font = text.CreateFont(_effects.Smooth);
		bool Fits(string line) => font.GetStringSize(line, HorizontalAlignment.Left, -1,
			text.Size).X <= Size.X;

		// Without a width yet there is nothing to fit: being resized builds again.
		if (Size.X <= 0 || Fits(_name))
			return _name;

		string[] letters = _name.EnumerateRunes().Select(letter => letter.ToString()).ToArray();
		int count = letters.Length - 1;
		while (count > 0 && !Fits(string.Concat(letters.Take(count)) + Ellipsis))
			count--;

		return string.Concat(letters.Take(count)) + Ellipsis;
	}
}
