using Godot;

// The buttons at the top of the widget list: Add widget and Show bounds.
public static class LayerListTools
{
	// The host is any node in the game, for the modal.
	public static Control[] Create(Node host, EditMode editMode, EditConfig settings)
	{
		ActionButton add = null;
		add = new ActionButton(new MenuEntry("",
			() => editMode.OpenMenuUnder(AddEntries(host, editMode), add),
			Tooltip: "Add widget: put a new widget on the overlay", Icon: Icons.Load("plus")));

		var bounds = new ToggleButton(new MenuEntry("",
			Tooltip: "Show bounds: outline every widget, also those with nothing to show",
			Icon: Icons.Load("border-none")), show =>
			{
				editMode.ShowBounds = show;
				settings.ShowBounds = show;
				ConfigLoader.SaveShowBounds(show);
			}, hasDot: false);
		bounds.ShowState(settings.ShowBounds);

		return [add, bounds];
	}

	private static MenuEntry[] AddEntries(Node host, EditMode editMode)
	{
		MenuEntry Add(string label, string type) => new(label, () => editMode.AddWidget(type));

		return [
			Add("Chat", "chat"),
			Add("Clock", "clock"),
			Add("Log", "log"),
			new MenuEntry("Image", () => ExplainImages(host)),
			Add("Sound button", "sound_button"),
			Add("Game space", "space"),
			new MenuEntry("Word randomizer", Children: [
				Add("Flash", "randomizer"),
				Add("Reel", "reel_randomizer"),
			]),
			// Widgets for trying out shared parts. More are added by the specs that need them.
			new MenuEntry("Test", Children: [
				Add("Files test", "test_files"),
				Add("Letter animation test", "test_letters"),
				Add("Motion test", "test_motion"),
				Add("Sprite test", "test_sprite"),
				Add("State test", "test_state"),
				Add("Surface test", "test_surface"),
				Add("Text test", "test_text"),
			]),
		];
	}

	// Images are added by dropping files, so we only say how.
	private static void ExplainImages(Node host)
	{
		Modal modal = null;
		var ok = new ActionButton(new MenuEntry("OK", () => modal.Close()));

		modal = new Modal("Add an image",
			"Drag PNG, JPG, GIF, ICO or SVG files from a folder onto the overlay " +
			"while edit mode is on.", ok);
		host.AddChild(modal);
	}
}
