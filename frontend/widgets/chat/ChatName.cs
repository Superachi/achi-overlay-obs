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
	// Something kept beside the name, or null.
	private Control _follower;
	private bool _followerAfter;
	private int _followerGap;
	// The follower's width and height as last laid out, zero while there is none.
	private Vector2 _followed;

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
		set
		{
			_label.HorizontalAlignment = value;
			Layout();
		}
	}

	// Keeps a control of ours right before or after the name's letters, gap pixels away,
	// in its minimum size. A hidden one takes no room. Null stops.
	public void Follow(Control follower, bool after, int gap)
	{
		_follower = follower;
		_followerAfter = after;
		_followerGap = gap;
		Layout();
	}

	// Call once in the tree, and again after the name's style changes.
	public void ShowName(string name, Color colour)
	{
		_name = name;
		TextStyle text = _style.NameText;
		ChatCard.ShowText(_label, text, colour, _effects.Smooth);
		Layout();
	}

	public override void _Process(double delta)
	{
		_age += delta;
		_effects.Age = _age;
		// The follower's size and visibility can change under us.
		if (_follower is not null && _followed != FollowerSize())
			Layout();
	}

	private Vector2 FollowerSize() =>
		_follower is { Visible: true } ? _follower.GetCombinedMinimumSize() : Vector2.Zero;

	// The room the follower takes from the name's line.
	private float Taken => _followed.X > 0 ? _followed.X + _followerGap : 0;

	// Sets our height, makes room for the follower and builds the name beside it.
	private void Layout()
	{
		TextStyle text = _style.NameText;
		float line = text.CreateFont(_effects.Smooth).GetHeight(text.Size);
		_followed = FollowerSize();
		float height = Mathf.Max(line, _followed.Y);
		CustomMinimumSize = new Vector2(Taken, height);
		_label.OffsetLeft = _followerAfter ? 0 : Taken;
		_label.OffsetRight = _followerAfter ? -Taken : 0;
		_label.OffsetTop = (height - line) / 2;
		Build();
	}

	private void Build()
	{
		string shown = Fitting();
		_label.Clear();
		_effects.Push(_label, shown.EnumerateRunes().Count(), _style.NameText.Size);
		_label.AddText(shown);
		_effects.Pop(_label);
		PlaceFollower(shown);
	}

	// Against the letters, which sit at the left or right of the room the label has.
	private void PlaceFollower(string shown)
	{
		if (_follower is null || _followed == Vector2.Zero)
			return;

		TextStyle text = _style.NameText;
		float width = text.CreateFont(_effects.Smooth)
			.GetStringSize(shown, HorizontalAlignment.Left, -1, text.Size).X;
		float start = _label.HorizontalAlignment == HorizontalAlignment.Right
			? Size.X - (_followerAfter ? Taken : 0) - width
			: _followerAfter ? 0 : Taken;
		float x = _followerAfter ? start + width + _followerGap : start - _followerGap - _followed.X;
		_follower.Size = _followed;
		_follower.Position = new Vector2(x, (CustomMinimumSize.Y - _followed.Y) / 2).Round();
	}

	// The name, or as much of it as fits with an ellipsis after it.
	private string Fitting()
	{
		TextStyle text = _style.NameText;
		Font font = text.CreateFont(_effects.Smooth);
		bool Fits(string line) => font.GetStringSize(line, HorizontalAlignment.Left, -1,
			text.Size).X <= Size.X - Taken;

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
