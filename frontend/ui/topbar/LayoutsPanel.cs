using System;
using Godot;

// Top bar > Layouts, in edit mode only: save the layout under a name, and load, rename or
// delete a saved one. The autosave is shown too, with a way back to what it was before
// the last load. Not part of the edit history.
public partial class LayoutsPanel : FloatingPanel
{
	private static readonly Vector2 SmallestSize = new(380, 160);

	private readonly Node _host;
	private readonly EditMode _editMode;
	private readonly LineEdit _name = new()
	{
		PlaceholderText = "Name for a new save",
		SizeFlagsHorizontal = SizeFlags.ExpandFill,
	};
	private readonly VBoxContainer _list = new();
	private readonly Label _status = new()
	{
		AutowrapMode = TextServer.AutowrapMode.WordSmart,
		Visible = false,
	};

	// Godot needs a constructor without parameters.
	public LayoutsPanel() { }

	// The host is any node in the game, for the modals.
	public LayoutsPanel(Node host, EditMode editMode, Func<Rect2> freeArea)
		: base("Layouts", () => editMode.IsOn, freeArea)
	{
		_host = host;
		_editMode = editMode;
		ThemeTypeVariation = "FrostedPanel";
		CustomMinimumSize = SmallestSize;
		Rows.AddChild(new HSeparator());

		var save = new ActionButton(new MenuEntry("Save", SaveNew,
			Tooltip: "Save the current layout under this name"));
		var row = new HBoxContainer();
		row.AddChild(_name);
		row.AddChild(save);
		Rows.AddChild(row);
		_name.TextSubmitted += _ => SaveNew();

		Rows.AddChild(_status);
		Rows.AddChild(new HSeparator());

		var scroll = new ScrollContainer
		{
			CustomMinimumSize = new Vector2(0, 220),
			HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
		};
		_list.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		scroll.AddChild(_list);
		Rows.AddChild(scroll);
		Rows.AddChild(new Control { CustomMinimumSize = new Vector2(0, Padding / 2) });
	}

	public override void _Ready()
	{
		base._Ready();
		Frost.Apply(this);
		// Also picks up files copied in by hand since it was last open.
		Refresh();
	}

	// Top left of the free area, below the top bar.
	protected override void Place()
	{
		Position = FreeArea().Position + new Vector2(Padding, Padding);
	}

	private void Refresh()
	{
		foreach (Node child in _list.GetChildren())
		{
			_list.RemoveChild(child);
			child.QueueFree();
		}

		AddAutosaveRows();
		_list.AddChild(new HSeparator());

		string[] slots = LayoutSlots.List();
		if (slots.Length == 0)
			_list.AddChild(new Label { Text = "No saved layouts yet.", Modulate = new Color(1, 1, 1, 0.6f) });

		foreach (string slot in slots)
			AddSlotRow(slot);
	}

	private void AddAutosaveRows()
	{
		_list.AddChild(new Label { Text = $"Autosave (changed {Changed(LayoutFiles.AutosavePath)})" });

		if (!LayoutSwitcher.HasBackup)
			return;

		var restore = new ActionButton(new MenuEntry("Restore previous autosave", AskRestore,
			Tooltip: $"Bring back the autosave from before the last load ({Changed(LayoutFiles.BackupPath)})"));
		var row = new HBoxContainer();
		row.AddChild(restore);
		_list.AddChild(row);
	}

	private void AddSlotRow(string slot)
	{
		bool readable = LayoutSlots.IsReadable(slot);
		var row = new HBoxContainer();
		row.AddChild(new Label
		{
			Text = readable ? slot : $"{slot} (can't be read)",
			SizeFlagsHorizontal = SizeFlags.ExpandFill,
			ClipText = true,
			Modulate = readable ? Colors.White : new Color(1, 1, 1, 0.5f),
		});

		var load = new ActionButton(new MenuEntry("Load", () => Load(slot),
			Tooltip: "Replace the overlay with this layout. The current one is kept as the previous autosave."))
		{
			Disabled = !readable,
		};
		row.AddChild(load);
		row.AddChild(new ActionButton(new MenuEntry("", () => AskRename(slot),
			Tooltip: "Rename", Icon: Icons.Load("pen-to-square"))));
		row.AddChild(new ActionButton(new MenuEntry("", () => AskDelete(slot),
			Tooltip: "Delete", Icon: Icons.Load("trash-can"), Style: "DangerButton")));
		_list.AddChild(row);
	}

	private static string Changed(string path)
	{
		long time = (long)FileAccess.GetModifiedTime(path);
		return DateTimeOffset.FromUnixTimeSeconds(time).ToLocalTime().ToString("yyyy-MM-dd HH:mm");
	}

	private void SaveNew()
	{
		string name = _name.Text.Trim();
		string problem = LayoutSlots.Validate(name);
		if (problem is not null)
		{
			Show(problem);
			return;
		}

		string existing = LayoutSlots.Find(name);
		if (existing is null)
		{
			Done(LayoutSlots.Save(name), clearName: true);
			return;
		}

		_host.AddChild(Modal.Confirm("Overwrite layout", $"\"{existing}\" will be replaced by the current layout.",
			"Overwrite", () => Done(LayoutSlots.Save(existing), clearName: true), "DangerButton"));
	}

	private void Load(string slot) => Done(_editMode.LoadLayout(slot));

	private void AskRestore()
	{
		_host.AddChild(Modal.Confirm("Restore previous autosave",
			"The current layout is replaced by the autosave from before the last load.",
			"Restore", () => Done(_editMode.LoadLayout(null)), "DangerButton"));
	}

	private void AskDelete(string slot)
	{
		_host.AddChild(Modal.Confirm("Delete layout", $"\"{slot}\" will be deleted for good.",
			"Delete", () => Done(LayoutSlots.Delete(slot)), "DangerButton"));
	}

	private void AskRename(string slot)
	{
		var box = new LineEdit { Text = slot };
		Modal modal = null;
		var cancel = new ActionButton(new MenuEntry("Cancel", () => modal.Close()));
		void Go()
		{
			modal.Close();
			Done(LayoutSlots.Rename(slot, box.Text.Trim()));
		}

		var rename = new ActionButton(new MenuEntry("Rename", Go));
		modal = new Modal("Rename layout", box, cancel, rename);
		_host.AddChild(modal);
		box.CallDeferred(Control.MethodName.GrabFocus);
		box.TextSubmitted += _ => Go();
	}

	// After an action: the list is up to date again, and a failure is told.
	private void Done(string problem, bool clearName = false)
	{
		if (problem is null && clearName)
			_name.Text = "";

		Show(problem);
		Refresh();
		// The list may have got shorter.
		CallDeferred(Control.MethodName.ResetSize);
	}

	private void Show(string message)
	{
		_status.Text = message ?? "";
		_status.Visible = message is not null;
	}
}
