using System.Threading.Tasks;
using Godot;

// Getting a panel with settings ready before it is shown.
public abstract partial class FloatingPanel
{
	// The time per frame for building rows, in microseconds.
	private const ulong RowBudget = 8000;

	// Builds the pages' rows a few per frame, then sizes us as FitPages does. We are
	// unseen meanwhile. False if we were closed, and so should not be shown.
	protected async Task<bool> Prepare(Vector2 smallest, params ConfigPage[] pages)
	{
		SceneTree tree = GetTree();
		int next = 0;
		bool BuildRow()
		{
			while (next < pages.Length)
			{
				if (pages[next].BuildNext())
					return true;

				next++;
			}

			return false;
		}

		bool more = true;
		while (more)
		{
			await tree.ToSignal(tree, SceneTree.SignalName.ProcessFrame);
			if (IsGone())
				return false;

			more = FrameBudget.Run(RowBudget, BuildRow);
		}

		await FitPages(pages, smallest);
		return !IsGone();
	}

	private bool IsGone()
	{
		return !IsInstanceValid(this) || IsQueuedForDeletion();
	}
}
