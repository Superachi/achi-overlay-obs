using System;
using System.Collections.Generic;
using Godot;

// A list of words laid out along one axis in slots, slid by a fractional position: at a
// whole position, word i of the list is in the first slot and the next ones follow.
// Words wrap round, so the strip never ends. Words moving in or out of the slots fade.
public partial class WordStrip : Control
{
	public const int MinShown = 2;
	public const int MaxShown = 12;

	// The values of Direction: which way the words move as the position grows.
	public const int Up = 0;
	public const int Down = 1;
	public const int Left = 2;
	public const int Right = 3;

	// One more than fit the slots, one more for each side's fading word.
	private readonly Control[] _holders = new Control[MaxShown + 2];
	private readonly CenteredText[] _texts = new CenteredText[MaxShown + 2];

	public int Shown { get; set; } = 5;
	public int Direction { get; set; } = Up;

	// Godot needs a constructor without parameters.
	public WordStrip() : this(new TextStyle()) { }

	public WordStrip(TextStyle style)
	{
		MouseFilter = MouseFilterEnum.Ignore;
		ClipContents = true;
		for (int i = 0; i < _holders.Length; i++)
		{
			_holders[i] = new Control { MouseFilter = MouseFilterEnum.Ignore, Visible = false };
			AddChild(_holders[i]);
			_texts[i] = new CenteredText(style);
			_holders[i].AddChild(_texts[i]);
			_texts[i].SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
		}
	}

	// Whether the words all fit the slots, so the strip can stand still.
	public bool Fits(int count) => count <= Shown;

	// Puts the words where the position says. Words fitting the slots are shown once and
	// centred; otherwise the list repeats as far as the slots reach.
	public void Place(IReadOnlyList<string> words, double position)
	{
		foreach (Control holder in _holders)
			holder.Visible = false;

		int count = words.Count;
		if (count == 0)
			return;

		bool vertical = Direction is Up or Down;
		float side = vertical ? Size.Y : Size.X;
		float spacing = side / Shown;
		Vector2 holderSize = vertical ? new Vector2(Size.X, spacing) : new Vector2(spacing, Size.Y);
		// Which way a word with a higher number sits from one with a lower number.
		Vector2 later = Direction switch
		{
			Up => Vector2.Down,
			Down => Vector2.Up,
			Left => Vector2.Right,
			_ => Vector2.Left,
		};

		bool fits = Fits(count);
		// Slots count from 0 at the start; the middle of them is (Shown - 1) / 2.
		double middle = (Shown - 1) / 2.0;
		double first = fits ? (Shown - count) / 2.0 : position;
		int from = fits ? 0 : (int)Math.Floor(position) - 1;
		int to = fits ? count - 1 : (int)Math.Ceiling(position) + Shown;

		for (int i = from; i <= to; i++)
		{
			// How many slots this word is from the middle one.
			double slots = fits ? i + first - middle : i - first - middle;
			double outside = Math.Max(0, Math.Abs(slots) - middle);
			float alpha = (float)(1 - Math.Min(1, outside));
			if (alpha <= 0)
				continue;

			int holderNumber = Mathf.PosMod(i, _holders.Length);
			Control holder = _holders[holderNumber];
			holder.Visible = true;
			holder.Size = holderSize;
			holder.Position = Size / 2 - holderSize / 2 + later * (float)(slots * spacing);
			holder.Modulate = new Color(1, 1, 1, alpha);
			_texts[holderNumber].Value = words[Mathf.PosMod(i, count)];
		}
	}
}
