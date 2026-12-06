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
			Add("Chat", ChatWidget.TypeId),
			Add("Clock", ClockWidget.TypeId),
			Add("Log", LogWidget.TypeId),
			new MenuEntry("Image", () => ExplainImages(host)),
			Add("Image frame", ImageFrameWidget.TypeId),
			Add("Sound button", SoundButtonWidget.TypeId),
			Add("Game space", SpaceWidget.TypeId),
			new MenuEntry("Word randomizer", Children: [
				Add("Flash", FlashRandomizerWidget.TypeId),
				Add("Reel", ReelRandomizerWidget.TypeId),
			]),
			// Widgets for trying out shared parts. More are added by the specs that need them.
			new MenuEntry("Test", Children: [
				Add("Files test", FilesTestWidget.TypeId),
				Add("Letter animation test", LetterTestWidget.TypeId),
				Add("Motion test", MotionTestWidget.TypeId),
				Add("Sprite test", SpriteTestWidget.TypeId),
				Add("State test", StateTestWidget.TypeId),
				Add("Surface test", SurfaceTestWidget.TypeId),
				Add("Text test", TextTestWidget.TypeId),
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
