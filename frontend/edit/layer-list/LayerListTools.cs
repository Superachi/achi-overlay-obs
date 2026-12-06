using Godot;

// The buttons at the top of the widget list: Add widget and Show bounds.
public static class LayerListTools
{
	// The host is any node in the game, for the modal.
	public static Control[] Create(Node host, EditMode editMode, EditConfig settings)
	{
		ActionButton add = null;
		add = new ActionButton(new MenuEntry("",
			() => editMode.OpenMenuUnder(AddWidgetEntries.Create(host, editMode.AddWidget), add),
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
}
