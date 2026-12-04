using System;
using Godot;

// The config menu's search: the box to type in, and filtering the pages by it.
public class ConfigSearch
{
	private readonly ConfigPage[] _pages;
	private readonly ConfigTabBar _tabBar;

	public LineEdit Box { get; } = new()
	{
		PlaceholderText = "Search settings",
		ClearButtonEnabled = true,
	};

	// Takes the pages' place when nothing matches.
	public Label NothingFound { get; } = new()
	{
		Text = "Nothing found",
		ThemeTypeVariation = "GroupTitle",
		Visible = false,
		HorizontalAlignment = HorizontalAlignment.Center,
		VerticalAlignment = VerticalAlignment.Center,
		SizeFlagsVertical = Control.SizeFlags.ExpandFill,
	};

	// True while pages are being shown and hidden, which then shouldn't pop in.
	public bool IsFiltering { get; private set; }

	// close is called for Escape in the box.
	public ConfigSearch(ConfigPage[] pages, ConfigTabBar tabBar, Action close)
	{
		_pages = pages;
		_tabBar = tabBar;
		Box.TextChanged += Filter;
		Box.GuiInput += @event =>
		{
			if (!@event.IsActionPressed("ui_cancel"))
				return;

			Box.AcceptEvent();
			close();
		};
	}

	// For when the box has just been shown or hidden.
	public void SetOpen(bool open)
	{
		if (open)
		{
			Focus();
		}
		else if (Box.Text != "")
		{
			// Clearing it this way doesn't report a change.
			Box.Clear();
			Filter("");
		}
	}

	// Ready to type in.
	public void Focus()
	{
		Box.GrabFocus();
		Box.Edit();
	}

	private void Filter(string text)
	{
		IsFiltering = true;
		bool any = _tabBar.Filter(text);
		NothingFound.Visible = !any;
		// Back to the top, as what was in view may be gone.
		foreach (ConfigPage page in _pages)
			page.ScrollVertical = 0;

		IsFiltering = false;
	}
}
