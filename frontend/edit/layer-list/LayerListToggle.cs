using Godot;

// The top bar's button for the widget list, only shown in edit mode. Whether the list
// is open, where and how large, is saved in the config file.
public static class LayerListToggle
{
	public static ToggleButton Create(Node host, EditMode editMode, AppConfig config)
	{
		LayerListConfig settings = config.LayerList;
		void Save() => ConfigLoader.SaveLayerList(settings);

		var toggle = new ToggleButton(new MenuEntry("Widget list",
			Tooltip: "A window to add, select, hide and reorder widgets"), show =>
			{
				editMode.ShowList = show;
				settings.Open = show;
				Save();
			});
		toggle.Visible = false;
		toggle.ShowState(settings.Open);

		// Set here, as the list with its button is not always there.
		editMode.ShowBounds = config.Edit.ShowBounds;
		editMode.ListTools = () => LayerListTools.Create(host, editMode, config.Edit);
		editMode.ListPosition = settings.Position;
		editMode.ListSize = settings.Size;
		editMode.ShowList = settings.Open;
		editMode.ListChanged += () =>
		{
			settings.Position = editMode.ListPosition;
			settings.Size = editMode.ListSize;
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
