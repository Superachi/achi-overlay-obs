using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

// Several words at once, rolling past and slowing to a stop with the winner in the
// middle. Each word has a text as big as the reel, so the winner stops exactly where
// the widget then shows it.
public partial class ReelStyle : SpinStyle
{
	public const int MinShown = 3;
	public const int MaxShown = 9;
	public const int DefaultShown = 5;
	public const int MaxStagger = 12;

	// The values of Direction: which way the words roll.
	public const int Down = 0;
	public const int Up = 1;
	public const int Left = 2;
	public const int Right = 3;

	// Words kept before the first and after the winner, enough for the most shown.
	private const int Pad = MaxShown / 2 + 1;
	// Seconds the other words take to go once the reel has stopped.
	private const float FadeTime = 0.6f;

	// Recycled as the words pass: word i uses holder i modulo their number.
	private readonly Control[] _holders = new Control[Pad * 2 + 1];
	private readonly CenteredText[] _texts = new CenteredText[Pad * 2 + 1];
	// The words of this spin: word i, counted in the middle, is at i + Pad.
	private string[] _words = [];
	// The word the winner is, so also how far the reel rolls.
	private int _last;
	// How far it had rolled when this spin started, in words.
	private double _from;
	private double _position;
	private double _time;
	private double _duration;
	private int _next;
	private bool _spinning;
	// Seconds of fading left.
	private double _fading;

	public int Shown { get; set; } = DefaultShown;
	public int Direction { get; set; } = Down;
	// Frames of 1/60 s the reel holds at each tick; 0 rolls smoothly.
	public int Stagger { get; set; }

	public override bool Lingers => _fading > 0;

	// Godot needs a constructor without parameters.
	public ReelStyle() : this(new TextStyle()) { }

	public ReelStyle(TextStyle style)
	{
		MouseFilter = MouseFilterEnum.Ignore;
		ClipContents = true;
		for (int i = 0; i < _holders.Length; i++)
		{
			// The holder moves, not the text: see MovingText.
			_holders[i] = new Control { MouseFilter = MouseFilterEnum.Ignore };
			AddChild(_holders[i]);
			_texts[i] = new CenteredText(style);
			_holders[i].AddChild(_texts[i]);
			_texts[i].SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
		}
	}

	public override void _Process(double delta)
	{
		if (_spinning || _fading <= 0)
			return;

		_fading -= delta;
		Modulate = new Color(1, 1, 1, (float)Math.Max(0, _fading / FadeTime));
		// Still follows the box and settings.
		Place();
	}

	public override void Start(IReadOnlyList<string> words, string winner, float duration,
		float startRate)
	{
		// During a spin, the words around the middle stay as they are.
		int middle = (int)Math.Floor(_position);
		string[] kept = _spinning
			? _words.Skip(middle).Take(Pad * 2 + 2).ToArray()
			: [];
		_from = _spinning ? _position - middle : 0;
		// Slowing down evenly to a stop covers half the words the start speed would.
		// The winner has to come after the words that stay.
		_last = Math.Max(kept.Length > 0 ? Pad + 3 : 1,
			Mathf.RoundToInt(startRate * duration / 2));
		_words = Sequence(words, winner, kept);

		_position = _from;
		_duration = duration;
		_time = 0;
		_next = 0;
		_spinning = true;
		_fading = 0;
		Modulate = Colors.White;
		Place();
		ShowDue();
	}

	public override bool Advance(double delta)
	{
		_time += delta;
		_position = ReelRoll.Position(_from, _last, _duration, _time, Stagger / 60.0);
		bool done = _time >= _duration;
		if (done)
		{
			_spinning = false;
			_fading = FadeTime;
		}

		Place();
		ShowDue();
		return done;
	}

	// The kept words, then random ones with the winner in its place. No word comes
	// twice in a row, unless there is only one.
	private string[] Sequence(IReadOnlyList<string> words, string winner, string[] kept)
	{
		var sequence = new string[_last + Pad * 2 + 1];
		kept.CopyTo(sequence, 0);
		int winnerAt = _last + Pad;
		sequence[winnerAt] = winner;
		for (int i = winnerAt + 1; i < sequence.Length; i++)
			sequence[i] = Pick(words, sequence[i - 1]);
		// Backwards from the winner, so no word comes twice next to it. The first one
		// picked also has to differ from the last one kept.
		for (int i = winnerAt - 1; i >= kept.Length; i--)
			sequence[i] = Pick(words, sequence[i + 1],
				i == kept.Length && i > 0 ? sequence[i - 1] : null);

		return sequence;
	}

	// A word other than both neighbours, or with too few words, other than the first.
	private static string Pick(IReadOnlyList<string> words, string neighbour,
		string other = null)
	{
		string[] others = words.Where(word => word != neighbour && word != other).ToArray();
		if (others.Length == 0)
			others = words.Where(word => word != neighbour).ToArray();

		return others.Length == 0 ? neighbour : others[GD.Randi() % others.Length];
	}

	// Puts the words around the middle where they are now, fainter towards the edges.
	private void Place()
	{
		bool vertical = Direction is Down or Up;
		float side = vertical ? Size.Y : Size.X;
		float spacing = side / Shown;
		// Words still to come wait on the side they roll in from.
		Vector2 coming = Direction switch
		{
			Up => Vector2.Down,
			Left => Vector2.Right,
			Right => Vector2.Left,
			_ => Vector2.Up,
		};

		int middle = (int)Math.Round(_position);
		for (int i = middle - Pad; i <= middle + Pad; i++)
		{
			int slot = Mathf.PosMod(i, _holders.Length);
			Control holder = _holders[slot];
			float away = (float)(i - _position) * spacing;
			float fraction = Math.Abs(away) / (side / 2);
			// Once stopped, the widget shows the winner itself.
			holder.Visible = fraction < 1 && (_spinning || i != _last);
			if (!holder.Visible)
				continue;

			_texts[slot].Value = _words[i + Pad];
			holder.Size = Size;
			holder.Position = coming * away;
			holder.Modulate = new Color(1, 1, 1, 1 - fraction * fraction);
		}
	}

	// A word counts as it reaches the middle. A long frame may pass several words;
	// each is still counted.
	private void ShowDue()
	{
		while (_next <= _last && _position >= _next)
		{
			ShowedWord(_next, _next == _last);
			_next++;
		}
	}
}
