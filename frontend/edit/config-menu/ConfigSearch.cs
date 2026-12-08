using System;
using Godot;

// The config menu's search: the box to type in, and filtering the pages by it.
public class ConfigSearch
{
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

	// close is called for Escape in the box.
	public ConfigSearch(ConfigTabBar tabBar, Action close)
	{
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
		bool any = _tabBar.Filter(text);
		NothingFound.Visible = !any;
	}
}
