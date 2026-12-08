using System.Threading.Tasks;
using Godot;

// Working out a panel's size from what is in it.
public abstract partial class FloatingPanel
{
	// How much of the window's height a panel may take by itself.
	private const float TallestShare = 0.6f;

	// True while a page is being measured, which takes a few frames.
	private bool _isFitting;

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
	protected async void GrowWithPage(ConfigPage page, Vector2 smallest)
	{
		if (_isFitting || !page.IsLaidOut || page.IsSearching
			|| page.ContentSize.Y <= page.FittedHeight)
			return;

		_isFitting = true;
		await Fit(page, smallest);
		_isFitting = false;
	}

	// Measures the page and grows for it. Takes two layouts, and does nothing if the
	// page is hidden or searched meanwhile.
	private async Task Fit(ConfigPage page, Vector2 smallest)
	{
		float heightBefore = Size.Y;
		// A scrollbar would narrow the rows, and so make them higher. Hidden only if it
		// won't be back, or it would blink; unseen, that doesn't matter.
		if (IsUnseen || Size.Y - page.Size.Y + page.ContentSize.Y <= LargestHeight())
			page.VerticalScrollMode = ScrollContainer.ScrollMode.ShowNever;

		await NextLayout();
		if (IsGone())
			return;

		bool measured = page.Visible && !page.IsSearching;
		if (measured)
			GrowFor(page, smallest);

		page.VerticalScrollMode = ScrollContainer.ScrollMode.Auto;
		await NextLayout();
		if (IsGone() || !measured || !page.Visible || page.IsSearching)
			return;

		TrimSpare(page, Mathf.Max(heightBefore, smallest.Y));
		// Read with the scrollbar back, if there is one: the rows may be higher with it,
		// which must not count as having grown.
		page.FittedHeight = page.ContentSize.Y;
	}

	// Takes back height we grew by that the page turned out not to need: rows measured
	// beside a scrollbar can get lower once it is gone. Never below the least given.
	private void TrimSpare(ConfigPage page, float least)
	{
		float spare = page.Size.Y - page.ContentSize.Y;
		if (page.GetVScrollBar().Visible || spare <= 0 || Size.Y <= least)
			return;

		CustomMinimumSize = new Vector2(Size.X, Mathf.Max(Size.Y - spare, least));
		Size = CustomMinimumSize;
	}

	// Makes us wider and higher where the page and what is around it need that, as far
	// as the limits allow. Never smaller than we are.
	private void GrowFor(ConfigPage page, Vector2 smallest)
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
