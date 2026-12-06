using System;
using System.Linq;
using Godot;

// A widget's properties: tabs, or a single page, each a list that scrolls. It opens
// beside the widget, or at the mouse without room there, and does not block.
public partial class ConfigMenu : FloatingPanel
{
	private const float Gap = 12;
	// We are as wide and high as our settings need, but never smaller than this. With
	// tabs that is worked out once, so that switching doesn't change the size.
	private static readonly Vector2 Smallest = new(340, 160);

	private readonly OverlayWidget _widget;
	// The only page while its height follows its settings, or else null.
	private SmoothScroll _fitted;
	// Both null for a single page, which has no search.
	private readonly ConfigSearch _search;
	// Switches the search on and off, on the title bar.
	private readonly ToggleButton _searchButton;
	private readonly ConfigTab[] _tabs;
	// Where the mouse was when we were asked for, as building takes a while.
	private Vector2 _askedAt;

	// Godot needs a constructor without parameters.
	public ConfigMenu() { }

	public ConfigMenu(OverlayWidget widget, ConfigTab[] tabs, Func<bool> stillWanted,
		Func<Rect2> freeArea)
		: base($"{WidgetTitle.Of(widget.Name)} - Properties", stillWanted, freeArea)
	{
		_widget = widget;
		_tabs = tabs;
		// Its colour's alpha is how strongly the glass is tinted.
		ThemeTypeVariation = "FrostedPanel";
		CustomMinimumSize = Smallest;

		Rows.AddChild(new HSeparator());
		// A single page needs no buttons to choose it, and no search.
		if (tabs.Length == 1)
		{
			AddOnlyPage(tabs[0]);
		}
		else
		{
			var tabBar = new ConfigTabBar(Rows, tabs, Padding, GrowWith);
			_search = new ConfigSearch(Rows.GetChildren().OfType<ConfigPage>().ToArray(), tabBar,
				() => _searchButton.SwitchOff());
			Rows.AddChild(_search.NothingFound);
			var entry = new MenuEntry("", Tooltip: "Search", Icon: Icons.Load("magnifying-glass"));
			_searchButton = AddTitleSwap(entry, _search.Box, _search.SetOpen);
		}

		// Ends the list, and its scrollbar, above the grip.
		Rows.AddChild(new Control { CustomMinimumSize = new Vector2(0, Padding / 2) });
		// Last, so it is on top in its corner.
		AddChild(new ResizeGrip(corner =>
		{
			// From now on the size is the user's.
			_fitted = null;
			ResizeTo(corner);
		}));
	}

	public override void _ExitTree()
	{
		// Tabs that show something outside the menu stop showing it.
		foreach (ConfigTab tab in _tabs ?? [])
			tab.Showing?.Invoke(false);
	}

	public override void _Ready()
	{
		// Before base, which starts the building.
		_askedAt = GetViewport().GetMousePosition();
		base._Ready();
		Frost.Apply(this);
	}

	// Builds the settings first. The open page's ones pop in along with the menu.
	protected override async void Open()
	{
		ConfigPage[] pages = Rows.GetChildren().OfType<ConfigPage>().ToArray();
		if (!await Prepare(Smallest, pages))
			return;

		base.Open();
		foreach (ConfigPage page in pages)
		{
			if (page.Visible)
				PopInSequence.Play(page);

			// From now on, each time its tab is selected.
			page.VisibilityChanged += () =>
			{
				if (page.Visible && _search?.IsFiltering != true)
					PopInSequence.Play(page);
			};
		}
	}

	public override void _Process(double delta)
	{
		// Every frame, as heights are only known after layout.
		if (_fitted is not null)
			FitHeight(_fitted, Smallest);

		base._Process(delta);
	}

	// Ctrl+F to search where there is a search; the rest, such as Escape, is every
	// panel's.
	public override void _UnhandledKeyInput(InputEvent @event)
	{
		// Not while we are still being built or sized.
		if (!IsUnseen && _search is not null && @event is InputEventKey { Pressed: true, Echo: false, Keycode: Key.F } key
			&& key.IsCommandOrControlPressed())
		{
			GetViewport().SetInputAsHandled();
			_searchButton.SwitchOn();
			// It may have been open already.
			_search.Focus();
			return;
		}

		base._UnhandledKeyInput(@event);
	}

	// Right of the widget, or left of it, or else where the mouse asked for us.
	protected override void Place()
	{
		// A single page isn't laid out yet, but its width is already known.
		Vector2 size = Size.Max(GetCombinedMinimumSize());
		Rect2 free = FreeArea();
		Rect2 bounds = _widget.Bounds;

		bool fitsRight = bounds.End.X + Gap + size.X <= free.End.X;
		bool fitsLeft = bounds.Position.X - Gap - size.X >= free.Position.X;

		Vector2 wanted;
		if (fitsRight)
			wanted = new Vector2(bounds.End.X + Gap, bounds.Position.Y);
		else if (fitsLeft)
			wanted = new Vector2(bounds.Position.X - Gap - size.X, bounds.Position.Y);
		else
			wanted = _askedAt;

		Position = wanted.Round();
		KeepInFreeArea();
		// Grow out of the corner nearest what we belong to.
		PivotOffset = new Vector2(!fitsRight && fitsLeft ? size.X : 0, 0);
	}

	// Moves the bottom right corner, within the free part of the screen.
	private void ResizeTo(Vector2 corner)
	{
		Vector2 largest = (FreeArea().End - Position).Max(Smallest);
		Vector2 size = (corner - Position).Clamp(Smallest, largest).Round();

		// The minimum too, or the container would not keep it.
		CustomMinimumSize = size;
		Size = size;
	}

	// Right below the title's line. The tab's name and tooltip aren't shown.
	private void AddOnlyPage(ConfigTab tab)
	{
		_fitted = new ConfigPage(tab, GrowWith);
		_fitted.Visible = true;
		Rows.AddChild(_fitted);
		// The only tab is on from the start.
		tab.Showing?.Invoke(true);
	}

	private static ConfigPage PageOf(Node node)
	{
		while (node is not ConfigPage)
			node = node.GetParent();

		return (ConfigPage)node;
	}

	// While a text box is dragged larger than the menu, the menu grows with it, and
	// back again, but never below the size it had when the drag started.
	private void GrowWith(TextArea area)
	{
		Vector2 start = default;
		// What the menu needs right of and below the box.
		Vector2 margin = default;

		area.DragStarted += () =>
		{
			_fitted = null;
			start = Size;
			// Right of the box, and below the list it is in, so it stays in sight.
			margin = new Vector2(Position.X + Size.X - area.BoxRect.End.X,
				Position.Y + Size.Y - PageOf(area).GetGlobalRect().End.Y);
		};
		area.CornerDragged += corner => ResizeTo(Position + start.Max(corner + margin - Position));
	}
}
