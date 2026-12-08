using System;
using System.Threading.Tasks;
using Godot;

// Getting a panel with settings ready before it is shown.
public abstract partial class FloatingPanel
{
	// Waits for the shown page to build its rows, then sizes us for it. We are unseen
	// meanwhile. False if we were closed, and so should not be shown.
	protected async Task<bool> Prepare(Vector2 smallest, ConfigPage page)
	{
		if (!await Until(() => page.IsBuilt))
			return false;

		// A hidden panel isn't laid out, so its wrapped text can't be measured.
		Visible = true;
		page.HoldScrollbar();
		if (!await Until(() => page.IsLaidOut))
			return false;

		GrowFor(page, smallest);
		// For a scrollbar to be in place before we are seen.
		if (!await Until(() => page.IsScrollbarBack))
			return false;

		await NextLayout();
		return !IsGone();
	}

	// Waits frame by frame. False if we were closed meanwhile.
	private async Task<bool> Until(Func<bool> done)
	{
		SceneTree tree = GetTree();
		while (!done())
		{
			await tree.ToSignal(tree, SceneTree.SignalName.ProcessFrame);
			if (IsGone())
				return false;
		}

		return true;
	}

	private bool IsGone()
	{
		return !IsInstanceValid(this) || IsQueuedForDeletion();
	}
}
