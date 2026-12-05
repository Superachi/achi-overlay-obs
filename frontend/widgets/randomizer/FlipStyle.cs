using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

// One word at a time in the same place, each staying longer than the one before.
public partial class FlipStyle : SpinStyle
{
	// Two, so one word can leave while the next comes in.
	private MovingText _text;
	private MovingText _other;
	private readonly Motion _enter;
	private readonly Motion _exit;
	// The words of this spin in order; the last is the winner.
	private string[] _sequence = [];
	private double _time;
	private double _duration;
	private int _next;
	// Whether this spin took over from one still going.
	private bool _carryOn;

	// Godot needs a constructor without parameters.
	public FlipStyle() : this(new TextStyle(), new Motion(), new Motion()) { }

	public FlipStyle(TextStyle style, Motion enter, Motion exit)
	{
		MouseFilter = MouseFilterEnum.Ignore;
		_enter = enter;
		_exit = exit;
		_text = AddText(style);
		_other = AddText(style);
	}

	public override void Start(IReadOnlyList<string> words, string winner, float duration,
		float startRate)
	{
		_carryOn = _next > 0 && _next < _sequence.Length;
		// Slowing down evenly to a stop covers half the words the start speed would.
		int steps = Math.Max(1, Mathf.RoundToInt(startRate * duration / 2));
		_sequence = new string[steps + 1];
		_sequence[steps] = winner;
		// Backwards from the winner, so no word comes twice in a row.
		for (int i = steps - 1; i >= 0; i--)
			_sequence[i] = Other(words, _sequence[i + 1]);
		// Nor the word on screen again.
		if (_carryOn && _sequence[0] == _text.Value)
			_sequence[0] = Other(words, _text.Value);

		_duration = duration;
		_time = 0;
		_next = 0;
		if (!_carryOn)
		{
			_text.Clear();
			_other.Clear();
		}

		ShowDue();
	}

	public override bool Advance(double delta)
	{
		_time += delta;
		ShowDue();
		// Settled once the winner has arrived and the word before it has left.
		return _next >= _sequence.Length && !_text.IsMoving && !_other.IsMoving;
	}

	private MovingText AddText(TextStyle style)
	{
		var text = new MovingText(style);
		AddChild(text);
		text.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
		return text;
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

	// The word shown leaves as the next comes in, both within the time that one stays.
	private void ShowNext()
	{
		// The winner, the last one, takes its motions' own time.
		float stays = _next == _sequence.Length - 1
			? Motion.MaxDuration
			: (float)(TimeOf(_next + 1) - TimeOf(_next));
		if (_next > 0 || _carryOn)
			_text.Leave(_exit, stays);

		(_text, _other) = (_other, _text);
		_text.Value = _sequence[_next];
		// The word leaving keeps its own.
		_text.ClipContents = ClipPassing && _next < _sequence.Length - 1;
		_text.Enter(_enter, stays);
	}

	// A long frame may pass several words; each is still counted.
	private void ShowDue()
	{
		while (_next < _sequence.Length && _time >= TimeOf(_next))
		{
			ShowNext();
			ShowedWord(_next, _next == _sequence.Length - 1);
			_next++;
		}
	}
}
