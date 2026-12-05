using System;
using System.Collections.Generic;
using Godot;

// How a word randomizer's spin looks. The widget picks the winner; a style only shows
// the way there, in nodes of its own, and must end on it. The widget shows the style
// while it spins, and after that for as long as it Lingers. See docs/code-style/WidgetParts.md to add one.
public abstract partial class SpinStyle : Control
{
	// A new word came by: its number in this spin, from 0, and whether it is the winner
	// being revealed.
	public event Action<int, bool> WordShown;

	// Whether passing words are cut off at the box's edges. The winner never is.
	public bool ClipPassing { get; set; }

	// Whether, once settled, it still has something to show around the winner.
	public virtual bool Lingers => false;

	// Starts a spin of this many seconds through the words, ending on the winner.
	// startRate is how many words a second pass at the start. Called during a spin, it
	// starts over from what is on screen.
	public abstract void Start(IReadOnlyList<string> words, string winner, float duration,
		float startRate);

	// Moves the spin on. True once it has settled on the winner.
	public abstract bool Advance(double delta);

	protected void ShowedWord(int number, bool reveal)
	{
		WordShown?.Invoke(number, reveal);
	}
}
