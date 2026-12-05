// The top bar's button for the widget list, only shown in edit mode. Whether the list
// is open, and where, is saved in the config file.
public static class LayerListToggle
{
	public static ToggleButton Create(EditMode editMode, LayerListConfig settings)
	{
		void Save() => ConfigLoader.SaveLayerList(settings);

		var toggle = new ToggleButton(new MenuEntry("Widget list",
			Tooltip: "A window with every widget, to select, hide and reorder them"), show =>
			{
				editMode.ShowList = show;
				settings.Open = show;
				Save();
			});
		toggle.Visible = false;
		toggle.ShowState(settings.Open);

		editMode.ShowList = settings.Open;
		editMode.ListPosition = settings.Position;
		editMode.ListMoved += position =>
		{
			settings.Position = position;
			Save();
		};
		// Closed with its own button or Escape.
		editMode.ListClosed += () =>
		{
			toggle.ShowState(false);
			settings.Open = false;
			Save();
		};

		return toggle;
	}
}
