using System.Linq;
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

	// Makes us as wide as the widest of the pages and what is around them needs, and
	// as high as FitHeight would for the tallest. One page is visible. Takes two
	// layouts, so call it while we are still see-through.
	protected async Task FitPages(SmoothScroll[] pages, Vector2 smallest)
	{
		SmoothScroll open = pages.First(page => page.Visible);
		// A hidden page isn't laid out, so its wrapped text can't be measured.
		Visible = true;
		foreach (SmoothScroll page in pages)
		{
			page.Visible = true;
			// A scrollbar would narrow the rows, and so make them higher.
			page.VerticalScrollMode = ScrollContainer.ScrollMode.ShowNever;
		}

		await NextLayout();
		if (!IsInstanceValid(this))
			return;

		// With every page shown, our minimum covers all of them.
		float width = GetCombinedMinimumSize().X;
		Vector2[] contents = pages.Select(page => page.GetChild<Control>(0).GetCombinedMinimumSize())
			.ToArray();
		float tallest = contents.Max(content => content.Y);
		foreach (SmoothScroll page in pages)
		{
			page.Visible = page == open;
			page.VerticalScrollMode = ScrollContainer.ScrollMode.Auto;
		}

		await NextLayout();
		if (!IsInstanceValid(this))
			return;

		float height = Mathf.Min(Size.Y - open.Size.Y + tallest, LargestHeight());
		// A page too high for that gets a scrollbar, which takes width beside its rows,
		// with a gap. That only widens us if those rows are what we are widest for.
		float listHeight = height - (Size.Y - open.Size.Y);
		float scrollBar = open.GetVScrollBar().GetCombinedMinimumSize().X + Padding;
		float sides = Size.X - open.Size.X;
		foreach (Vector2 content in contents.Where(content => content.Y > listHeight))
			width = Mathf.Max(width, content.X + sides + scrollBar);

		width = Mathf.Min(width, FreeArea().Size.X);
		CustomMinimumSize = new Vector2(width, height).Max(smallest);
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
