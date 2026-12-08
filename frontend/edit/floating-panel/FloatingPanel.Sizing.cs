using System.Threading.Tasks;
using Godot;

// Working out a panel's size from what is in it.
public abstract partial class FloatingPanel
{
	// How much of the window's height a panel may take by itself.
	private const float TallestShare = 0.6f;

	// Makes us as high as what is around the page plus all of its content, as far
	// as the limit allows. Call every frame: heights are only known after layout.
	protected void FitHeight(SmoothScroll page, Vector2 smallest)
	{
		float content = page.GetChild<Control>(0).GetCombinedMinimumSize().Y;
		float height = Mathf.Min(Size.Y - page.Size.Y + content, LargestHeight());

		CustomMinimumSize = new Vector2(smallest.X, Mathf.Max(height, smallest.Y));
		Size = CustomMinimumSize;
	}

	// For a panel with tabs: makes room for the shown page once it is complete, and
	// again when a setting reveals more rows. Not during a search, which leaves out
	// settings. Call every frame.
	protected void GrowWithPage(ConfigPage page, Vector2 smallest)
	{
		if (page.IsLaidOut && !page.IsSearching && page.ContentSize.Y > page.FittedHeight)
			GrowFor(page, smallest);
	}

	// Grows for the page. A scrollbar would narrow the rows, which can make them wrap
	// and so higher, so it is switched off meanwhile. All of it is laid out on the
	// spot: nothing in between is drawn, so nothing blinks.
	private void GrowFor(ConfigPage page, Vector2 smallest)
	{
		// As it is now, to notice when it gets higher than this.
		page.FittedHeight = page.ContentSize.Y;
		// At the largest height there is nothing to gain, and big pages cost the most.
		if (!page.GetVScrollBar().Visible || Size.Y >= LargestHeight())
		{
			Enlarge(page, smallest);
			return;
		}

		int scrolled = page.ScrollVertical;
		page.VerticalScrollMode = ScrollContainer.ScrollMode.ShowNever;
		LayOutNow(page);
		Enlarge(page, smallest);

		// Laid out at the new size first, or the old scrollbar could come back for it.
		LayOutNow(this);
		page.VerticalScrollMode = ScrollContainer.ScrollMode.Auto;
		LayOutNow(this);
		page.ScrollVertical = scrolled;
	}

	// Makes us wider and higher where the page and what is around it need that, as far
	// as the limits allow. Never smaller than we are.
	private void Enlarge(ConfigPage page, Vector2 smallest)
	{
		Vector2 content = page.ContentSize;
		float around = Size.Y - page.Size.Y;
		float height = Mathf.Min(around + content.Y, LargestHeight());
		float width = Size.X - page.Size.X + content.X;
		// A page too high for that gets a scrollbar, which takes width beside its rows,
		// with a gap.
		if (content.Y > height - around)
			width += page.GetVScrollBar().GetCombinedMinimumSize().X + Padding;

		width = Mathf.Min(width, FreeArea().Size.X);
		CustomMinimumSize = new Vector2(width, height).Max(Size).Max(smallest);
		Size = CustomMinimumSize;
	}

	// Sorts what is shown from here down now, instead of at the end of the frame, and
	// has the sizes worked out again, which are otherwise kept until then.
	private static void LayOutNow(Node node)
	{
		if (node is Control { Visible: false })
			return;

		if (node is Container container)
			container.Notification((int)Container.NotificationSortChildren);

		foreach (Node child in node.GetChildren())
			LayOutNow(child);

		(node as Control)?.UpdateMinimumSize();
	}

	// The most we make ourselves. The user may still drag us higher.
	private float LargestHeight()
	{
		return Mathf.Min(Mathf.Round(GetViewportRect().Size.Y * TallestShare), FreeArea().Size.Y);
	}

	// Two frames: the first signal can come before the layout that is waiting.
	private async Task NextLayout()
	{
		SceneTree tree = GetTree();
		for (int frame = 0; frame < 2 && IsInstanceValid(this); frame++)
			await ToSignal(tree, SceneTree.SignalName.ProcessFrame);
	}
}
