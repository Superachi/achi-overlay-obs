using System;
using System.Linq;
using Godot;

// A widget's properties: tabs, or a single page, each a list that scrolls. It opens
// beside the widget, or at the mouse without room there, and does not block.
public partial class ConfigMenu : FloatingPanel
{
	private const float Gap = 12;
	// With tabs a fixed size, so that switching doesn't change it.
	private static readonly Vector2 TabbedSize = new(480, 560);
	// A single page is as high as its settings need.
	private static readonly Vector2 SinglePageSize = new(340, 160);

	private readonly OverlayWidget _widget;
	// The smallest the grip allows.
	private readonly Vector2 _smallest;
	// The only page while its height follows its settings, or else null.
	private SmoothScroll _fitted;
	// Both null for a single page, which has no search.
	private readonly ConfigSearch _search;
	// Switches the search on and off, on the title bar.
	private readonly ToggleButton _searchButton;

	// Godot needs a constructor without parameters.
	public ConfigMenu() { }

	public ConfigMenu(OverlayWidget widget, ConfigTab[] tabs, Func<bool> stillWanted,
		Func<Rect2> freeArea)
		: base($"{WidgetTitle.Of(widget.Name)} - Properties", stillWanted, freeArea)
	{
		_widget = widget;
		// Its colour's alpha is how strongly the glass is tinted.
		ThemeTypeVariation = "FrostedPanel";
		_smallest = tabs.Length == 1 ? SinglePageSize : TabbedSize;
		CustomMinimumSize = _smallest;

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

	// The open page's settings pop in along with the menu.
	public override void _Ready()
	{
		base._Ready();
		Frost.Apply(this);

		foreach (SmoothScroll page in Rows.GetChildren().OfType<SmoothScroll>())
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
			FitHeight();

		base._Process(delta);
	}

	// Ctrl+F to search where there is a search, and Escape that nothing else wanted, such as a box being
	// typed in.
	public override void _UnhandledKeyInput(InputEvent @event)
	{
		if (_search is not null && @event is InputEventKey { Pressed: true, Echo: false, Keycode: Key.F } key
			&& key.IsCommandOrControlPressed())
		{
			GetViewport().SetInputAsHandled();
			_searchButton.SwitchOn();
			// It may have been open already.
			_search.Focus();
			return;
		}

		if (!@event.IsActionPressed("ui_cancel"))
			return;

		GetViewport().SetInputAsHandled();
		Close();
	}

	// Right of the widget, or left of it, or else by the mouse.
	protected override void Place()
	{
		Vector2 size = _smallest;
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
			wanted = GetViewport().GetMousePosition();

		Position = wanted.Round();
		KeepInFreeArea();
		// Grow out of the corner nearest what we belong to.
		PivotOffset = new Vector2(!fitsRight && fitsLeft ? size.X : 0, 0);
	}

	// What is around the page, plus all of its content, as far as the screen allows.
	private void FitHeight()
	{
		float content = _fitted.GetChild<Control>(0).GetCombinedMinimumSize().Y;
		float height = Mathf.Min(Size.Y - _fitted.Size.Y + content, FreeArea().Size.Y);

		CustomMinimumSize = new Vector2(_smallest.X, Mathf.Max(height, _smallest.Y));
		Size = CustomMinimumSize;
	}

	// Moves the bottom right corner, within the free part of the screen.
	private void ResizeTo(Vector2 corner)
	{
		Vector2 largest = (FreeArea().End - Position).Max(_smallest);
		Vector2 size = (corner - Position).Clamp(_smallest, largest).Round();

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
			margin = new Vector2(Position.X + Size.X - area.BoxRect.End.X, Padding);
		};
		area.CornerDragged += corner => ResizeTo(Position + start.Max(corner + margin - Position));
	}
}
