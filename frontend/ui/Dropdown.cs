using Godot;

// A button that opens a list of entries, using Godot's PopupMenu.
public partial class Dropdown : MenuButton
{
	// Godot needs a constructor without parameters.
	public Dropdown() { }

	public Dropdown(MenuEntry entry)
	{
		Text = entry.Label;
		TooltipText = entry.Tooltip ?? "";
		Icon = entry.Icon;
		// MenuButton is flat by default. This makes it look like our other buttons.
		Flat = false;
		Fill(GetPopup(), entry.Children ?? []);
	}

	// Calls itself for entries with children, so submenus work at any depth.
	private static void Fill(PopupMenu menu, MenuEntry[] entries)
	{
		// Each item's id is its index in the entries of its own menu.
		for (int id = 0; id < entries.Length; id++)
		{
			MenuEntry entry = entries[id];
			if (entry.Children is null)
			{
				menu.AddItem(entry.Label, id);
			}
			else
			{
				var submenu = new PopupMenu();
				Fill(submenu, entry.Children);
				menu.AddSubmenuNodeItem(entry.Label, submenu, id);
			}

			// Items are added in order, so the id is also the item's index.
			menu.SetItemTooltip(id, entry.Tooltip ?? "");
			menu.SetItemIcon(id, entry.Icon);
		}

		menu.IdPressed += id => entries[id].OnPressed?.Invoke();
	}
}
