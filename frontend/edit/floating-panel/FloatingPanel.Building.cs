using System.Threading.Tasks;
using Godot;

// Getting a panel with settings ready before it is shown.
public abstract partial class FloatingPanel
{
	// Waits for the shown page to build its rows, then sizes us for it. We are unseen
	// meanwhile. False if we were closed, and so should not be shown.
	protected async Task<bool> Prepare(Vector2 smallest, ConfigPage page)
	{
		SceneTree tree = GetTree();
		while (!page.IsBuilt)
		{
			await tree.ToSignal(tree, SceneTree.SignalName.ProcessFrame);
			if (IsGone())
				return false;
		}

		// A hidden panel isn't laid out, so its wrapped text can't be measured.
		Visible = true;
		// Unseen, the scrollbar can simply be off while we measure.
		page.VerticalScrollMode = ScrollContainer.ScrollMode.ShowNever;
		await NextLayout();
		if (IsGone())
			return false;

		GrowFor(page, smallest);
		page.VerticalScrollMode = ScrollContainer.ScrollMode.Auto;
		// For a scrollbar to be in place before we are seen, which makes rows higher.
		await NextLayout();
		if (IsGone())
			return false;

		page.FittedHeight = page.ContentSize.Y;
		return true;
	}

	private bool IsGone()
	{
		return !IsInstanceValid(this) || IsQueuedForDeletion();
	}
}
