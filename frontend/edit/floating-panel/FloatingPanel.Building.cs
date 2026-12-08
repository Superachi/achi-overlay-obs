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
		await Fit(page, smallest);
		return !IsGone();
	}

	private bool IsGone()
	{
		return !IsInstanceValid(this) || IsQueuedForDeletion();
	}
}
