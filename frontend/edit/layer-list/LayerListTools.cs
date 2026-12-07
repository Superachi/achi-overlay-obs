using Godot;

// The buttons at the top of the widget list: Add widget and Show bounds.
public static class LayerListTools
{
	public static Control[] Create(EditMode editMode, EditConfig settings)
	{
		ActionButton add = null;
		add = new ActionButton(new MenuEntry("",
			() => editMode.OpenMenuUnder(AddWidgetEntries.Create(editMode.AddWidget), add),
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
