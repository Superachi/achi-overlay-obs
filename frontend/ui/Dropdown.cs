using Godot;

// A button that opens a list of entries, using Godot's PopupMenu.
public partial class Dropdown : MenuButton
{
	private readonly MenuEntry[] _entries = [];

	// Godot needs a constructor without parameters.
	public Dropdown() { }

	public Dropdown(string text, params MenuEntry[] entries)
	{
		Text = text;
		// MenuButton is flat by default. This makes it look like our other buttons.
		Flat = false;
		_entries = entries;

		PopupMenu menu = GetPopup();
		// Each item's id is its index in the entries.
		for (int id = 0; id < entries.Length; id++)
			menu.AddItem(entries[id].Label, id);

		menu.IdPressed += OnIdPressed;
	}

	private void OnIdPressed(long id)
	{
		_entries[id].OnPressed?.Invoke();
	}
}
