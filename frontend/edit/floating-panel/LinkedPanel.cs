using System.Linq;
using Godot;

// A floating panel that belongs to another one, its owner: it opens beside it, is
// joined to it by a dotted line and closes with it. A ConfigPage as content makes
// it as high as its settings; other content sets its own size.
public partial class LinkedPanel : FloatingPanel
{
	private const float Gap = 48;
	// How much lower each further window of one owner opens, so none hides another.
	private const float Step = 32;
	private const float Width = 340;

	private readonly FloatingPanel _owner;
	// Empty for content that isn't settings. A page, or a container of pages as a
	// ConfigTabBar makes, of which one is shown.
	private readonly ConfigPage[] _pages;

	// Godot needs a constructor without parameters.
	public LinkedPanel() { }

	private LinkedPanel(FloatingPanel owner, string title, Control content)
		: base(title, () => IsInstanceValid(owner) && !owner.IsClosing, owner.FreeArea)
	{
		_owner = owner;
		_pages = content is ConfigPage page ? [page] : [.. content.GetChildren().OfType<ConfigPage>()];
		// Its colour's alpha is how strongly the glass is tinted.
		ThemeTypeVariation = "FrostedPanel";
		CustomMinimumSize = new Vector2(Width, 0);

		Rows.AddChild(new HSeparator());
		Rows.AddChild(content);
		Rows.AddChild(new Control { CustomMinimumSize = new Vector2(0, Padding / 2) });
	}

	public override void _Ready()
	{
		base._Ready();
		Frost.Apply(this);
	}

	// A page of settings is built first, and pops in along with us.
	protected override async void Open()
	{
		if (_pages.Length > 0 && !await Prepare(new Vector2(Width, 0), _pages))
			return;

		base.Open();
		if (Shown() is { } page)
			PopInSequence.Play(page);

		// From now on, each time another tab is selected.
		foreach (ConfigPage tab in _pages)
		{
			tab.VisibilityChanged += () =>
			{
				if (tab.Visible)
					PopInSequence.Play(tab);
			};
		}
	}

	// The page that is on, if there are pages.
	private ConfigPage Shown() => _pages.FirstOrDefault(page => page.Visible);

	public override void _Process(double delta)
	{
		// Every frame, as heights are only known after layout.
		if (Shown() is { } page)
			FitHeight(page, new Vector2(Width, 0));

		base._Process(delta);
	}

	// Opens a window for the panel that source is in.
	public static LinkedPanel Open(Node source, LinkedWindow window)
	{
		FloatingPanel owner = Around(source);
		var panel = new LinkedPanel(owner, window.Title, window.Content());

		// Beside the owner, and so drawn and given input in the order of the two.
		Node parent = owner.GetParent();
		// The line goes before every panel. They only ever move to the end, so it
		// stays behind them all.
		var line = new LinkLine(owner, panel);
		int first = parent.GetChildren().OfType<FloatingPanel>().First().GetIndex();
		parent.AddChild(line);
		parent.MoveChild(line, first);
		parent.AddChild(panel);
		return panel;
	}

	// Right of the owner, or left of it, or else over it at the screen's edge.
	protected override void Place()
	{
		Vector2 size = Size.Max(GetCombinedMinimumSize());
		Rect2 free = FreeArea();
		Rect2 beside = _owner.GetRect();

		bool fitsRight = beside.End.X + Gap + size.X <= free.End.X;
		bool fitsLeft = beside.Position.X - Gap - size.X >= free.Position.X;
		float x = fitsRight ? beside.End.X + Gap
			: fitsLeft ? beside.Position.X - Gap - size.X
			: free.End.X - size.X;
		int earlier = GetParent().GetChildren().OfType<LinkedPanel>()
			.Count(other => other != this && other._owner == _owner && !other.IsClosing);

		Position = new Vector2(x, beside.Position.Y + earlier * Step).Round();
		KeepInFreeArea();
		// Grow out of the side nearest the owner.
		PivotOffset = new Vector2(!fitsRight && fitsLeft ? size.X : 0, 0);
	}
}
