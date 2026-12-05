using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

// One word at a time in the same place, each staying longer than the one before.
public partial class FlipStyle : SpinStyle
{
	private readonly CenteredText _text;
	// The words of this spin in order; the last is the winner.
	private string[] _sequence = [];
	private double _time;
	private double _duration;
	private int _next;

	// Godot needs a constructor without parameters.
	public FlipStyle() : this(new TextStyle()) { }

	public FlipStyle(TextStyle style)
	{
		MouseFilter = MouseFilterEnum.Ignore;
		_text = new CenteredText(style);
		AddChild(_text);
		_text.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
	}

	public override void Start(IReadOnlyList<string> words, string winner, float duration,
		float startRate)
	{
		// Slowing down evenly to a stop covers half the words the start speed would.
		int steps = Math.Max(1, Mathf.RoundToInt(startRate * duration / 2));
		_sequence = new string[steps + 1];
		_sequence[steps] = winner;
		// Backwards from the winner, so no word comes twice in a row.
		for (int i = steps - 1; i >= 0; i--)
			_sequence[i] = Other(words, _sequence[i + 1]);

		_duration = duration;
		_time = 0;
		_next = 0;
		ShowDue();
	}

	public override bool Advance(double delta)
	{
		_time += delta;
		ShowDue();
		return _next >= _sequence.Length;
	}

	private static string Other(IReadOnlyList<string> words, string than)
	{
		string[] others = words.Where(word => word != than).ToArray();
		return others.Length == 0 ? than : others[GD.Randi() % others.Length];
	}

	// When a word comes up: an ease-out curve turned around, the last one at the end.
	private double TimeOf(int step)
	{
		int last = _sequence.Length - 1;
		return _duration * (1 - Math.Sqrt(1 - (double)step / last));
	}

	// A long frame may pass several words; each is still counted.
	private void ShowDue()
	{
		while (_next < _sequence.Length && _time >= TimeOf(_next))
		{
			_text.Value = _sequence[_next];
			ShowedWord(_next, _next == _sequence.Length - 1);
			_next++;
		}
	}
}
