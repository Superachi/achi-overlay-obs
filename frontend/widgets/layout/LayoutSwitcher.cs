using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Godot;

// Replaces the widgets on the overlay with a slot's. The one entry point for switching
// layouts, in three steps so that a transition can later wrap the swap:
//   Prepare: check the slot can be read. Nothing has changed yet.
//   Swap:    back up the autosave, copy the slot over it, replace the widgets.
//   Finish:  log the result.
// Every method gives back a message for the user, or null on success.
public static class LayoutSwitcher
{
	private static readonly Logger _log = Log.For("Layout");
	private static readonly Logger _data = Log.For(LogFilter.DataCategory);

	public static bool HasBackup => FileAccess.FileExists(LayoutFiles.BackupPath);

	// The widgets are the children of widgetParent. Clears nothing else: the caller
	// deals with what points at the old widgets, such as the selection and edit history.
	public static string Load(Node widgetParent, string slot)
	{
		return Run(widgetParent, slot, LayoutFiles.LayoutPath(slot), LayoutFiles.StatePath(slot), backup: true);
	}

	// Brings back the autosave as it was before the last load.
	public static string RestoreBackup(Node widgetParent)
	{
		if (!HasBackup)
			return "There is no earlier autosave.";

		return Run(widgetParent, "previous autosave", LayoutFiles.BackupPath, LayoutFiles.BackupStatePath,
			backup: false);
	}

	private static string Run(Node parent, string name, string layoutPath, string statePath, bool backup)
	{
		using var _ = Log.Scope("Operation", LayoutFiles.NewOperation());
		var clock = Stopwatch.StartNew();
		_data.Info("Loading {Slot}", name);

		var layout = new ConfigFile();
		string problem = Prepare(layout, layoutPath, clock);
		if (problem is not null)
			return problem;

		problem = Swap(parent, layoutPath, statePath, backup, clock, out int created);
		if (problem is not null)
			return problem;

		int skipped = layout.GetSections().Length - created;
		_data.Info("Loaded {Slot}: {Created} widgets, {Skipped} skipped", name, created, skipped);
		return null;
	}

	private static string Prepare(ConfigFile layout, string path, Stopwatch clock)
	{
		Error error = layout.Load(path);
		Step("read", clock);
		if (error == Error.Ok)
			return null;

		_data.Error("Could not read {Path}: {Error}. The autosave is unchanged.", path, error);
		return $"Could not read that layout ({error}). Nothing was changed.";
	}

	private static string Swap(Node parent, string layoutPath, string statePath, bool backup,
		Stopwatch clock, out int created)
	{
		created = 0;
		// Files first: a failure here leaves the overlay and the autosave as they were.
		if (backup)
		{
			Error saved = LayoutFiles.Copy(LayoutFiles.AutosavePath, LayoutFiles.BackupPath);
			if (saved == Error.Ok)
				saved = LayoutFiles.CopyState(LayoutFiles.AutosaveStatePath, LayoutFiles.BackupStatePath);

			if (saved != Error.Ok)
				return Failed("back up the autosave", saved);

			_data.Info("Backed up the autosave");
		}

		// State first: the layout is what makes the switch, so it comes last.
		Error error = LayoutFiles.CopyState(statePath, LayoutFiles.AutosaveStatePath);
		if (error == Error.Ok)
			error = LayoutFiles.Copy(layoutPath, LayoutFiles.AutosavePath);

		if (error != Error.Ok)
		{
			if (backup)
				PutBackBackup();

			return Failed("copy the layout", error);
		}

		Step("copy", clock);

		// Out of the tree at once, as a node waiting to be freed still holds its name.
		foreach (OverlayWidget old in parent.GetChildren().OfType<OverlayWidget>().ToArray())
		{
			parent.RemoveChild(old);
			old.QueueFree();
		}

		List<OverlayWidget> widgets = LayoutLoader.Load();
		foreach (OverlayWidget widget in widgets)
			parent.AddChild(widget);

		created = widgets.Count;
		Step("swap", clock);
		return null;
	}

	// After a failed copy: the autosave as it was, as far as that can be done.
	private static void PutBackBackup()
	{
		Error error = LayoutFiles.Copy(LayoutFiles.BackupPath, LayoutFiles.AutosavePath);
		if (error == Error.Ok)
			error = LayoutFiles.CopyState(LayoutFiles.BackupStatePath, LayoutFiles.AutosaveStatePath);

		if (error != Error.Ok)
			_data.Error("Could not put back the autosave: {Error}", error);
		else
			_data.Info("Put back the autosave after a failed load");
	}

	private static string Failed(string what, Error error)
	{
		_data.Error("Could not {What}: {Error}", what, error);
		return $"Could not {what} ({error}). See the log.";
	}

	private static void Step(string step, Stopwatch clock)
	{
		_log.Debug("Step {Step} done at {Ms} ms", step, clock.ElapsedMilliseconds);
	}
}
