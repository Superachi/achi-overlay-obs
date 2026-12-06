using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

// The manual save slots: copies of the autosave under a name, kept next to it.
// Static store, like WidgetState. Loading one is LayoutSwitcher's job.
// Every method that can fail gives back a message for the user, or null on success.
public static class LayoutSlots
{
	private static readonly Logger _log = Log.For("Layout");
	// Changing or removing a slot is always on record.
	private static readonly Logger _data = Log.For(LogFilter.DataCategory);

	private const int LongestName = 40;
	private const string LegacyLayout = "user://layout.cfg";
	private const string LegacyState = "user://state.cfg";
	// Names Windows keeps for devices, which can't be files.
	private static readonly HashSet<string> DeviceNames = new(
		["CON", "PRN", "AUX", "NUL", .. Enumerable.Range(1, 9).SelectMany(n => new[] { $"COM{n}", $"LPT{n}" })]);
	private static readonly char[] Forbidden = "\\/:*?\"<>|.".ToCharArray();

	// At startup, before the layout is read: the folder, and the autosave moved in
	// from where it used to be.
	public static void Prepare()
	{
		LayoutFiles.EnsureFolder();
		// Each on its own: a crash between the two must not lose the second.
		Move(LegacyLayout, LayoutFiles.AutosavePath);
		Move(LegacyState, LayoutFiles.AutosaveStatePath);
	}

	private static void Move(string from, string to)
	{
		// Never over an autosave that is there already.
		if (!FileAccess.FileExists(from) || FileAccess.FileExists(to))
			return;

		Error error = DirAccess.RenameAbsolute(from, to);
		if (error != Error.Ok)
			_log.Error("Could not move {From} to {To}: {Error}", from, to, error);
		else
			_data.Info("Moved {From} to {To}", from, to);
	}

	// The names of the manual slots, in order. Includes ones that can't be read.
	public static string[] List()
	{
		if (!DirAccess.DirExistsAbsolute(LayoutFiles.Folder))
			return [];

		return DirAccess.GetFilesAt(LayoutFiles.Folder)
			.Where(LayoutFiles.IsLayoutFile)
			.Select(file => file[..^".cfg".Length])
			.Where(name => !IsReserved(name))
			.Order(StringComparer.OrdinalIgnoreCase)
			.ToArray();
	}

	// Whether the slot can be read, so it can be loaded.
	public static bool IsReadable(string name)
	{
		return new ConfigFile().Load(LayoutFiles.LayoutPath(name)) == Error.Ok;
	}

	// The slot of this name, in the spelling it has on disk, or null.
	public static string Find(string name)
	{
		return List().FirstOrDefault(slot => string.Equals(slot, name, StringComparison.OrdinalIgnoreCase));
	}

	// Why the name can't be used for a slot, or null if it can.
	public static string Validate(string name)
	{
		if (string.IsNullOrWhiteSpace(name))
			return "Give the layout a name.";

		if (name != name.Trim() || name.Length > LongestName)
			return $"A name has at most {LongestName} characters, with no space at either end.";

		if (name.IndexOfAny(Forbidden) >= 0 || name.Any(char.IsControl))
			return "A name can't contain any of  \\ / : * ? \" < > |  or a dot.";

		if (IsReserved(name))
			return "\"autosave\" is the working copy and can't be used as a name.";

		if (DeviceNames.Contains(name.ToUpperInvariant()))
			return "Windows doesn't allow that name for a file.";

		return null;
	}

	private static bool IsReserved(string name)
	{
		return string.Equals(name, LayoutFiles.Autosave, StringComparison.OrdinalIgnoreCase);
	}

	// Copies the autosave and its state into a slot, replacing one of that name.
	// Widgets that were deleted are left out: a slot has no use for their undo.
	public static string Save(string name)
	{
		string problem = Validate(name);
		if (problem is not null)
			return problem;

		using var _ = Log.Scope("Operation", LayoutFiles.NewOperation());
		string existing = Find(name);
		name = existing ?? name;

		var layout = new ConfigFile();
		Error error = layout.Load(LayoutFiles.AutosavePath);
		if (error != Error.Ok)
			return Failed("read", LayoutFiles.AutosavePath, error);

		foreach (string section in layout.GetSections())
		{
			if (layout.GetValue(section, "deleted", false).AsBool())
				layout.EraseSection(section);
		}

		// State first: the layout is what makes the slot, so it comes last.
		error = SaveState(layout, name);
		if (error != Error.Ok)
			return Failed("write", LayoutFiles.StatePath(name), error);

		error = LayoutFiles.Write(layout, LayoutFiles.LayoutPath(name));
		if (error != Error.Ok)
			return Failed("write", LayoutFiles.LayoutPath(name), error);

		_data.Info("Saved slot {Slot} with {Count} widgets, overwrote: {Overwrote}",
			name, layout.GetSections().Length, existing is not null);
		return null;
	}

	// The autosave's state, of the widgets that are in the slot.
	private static Error SaveState(ConfigFile layout, string name)
	{
		var state = new ConfigFile();
		Error error = state.Load(LayoutFiles.AutosaveStatePath);
		if (error == Error.FileNotFound)
			return LayoutFiles.CopyState(LayoutFiles.AutosaveStatePath, LayoutFiles.StatePath(name));

		if (error != Error.Ok)
			return error;

		foreach (string section in state.GetSections().Where(section => !layout.HasSection(section)))
			state.EraseSection(section);

		return LayoutFiles.Write(state, LayoutFiles.StatePath(name));
	}

	public static string Rename(string name, string newName)
	{
		string problem = Validate(newName);
		if (problem is not null)
			return problem;

		string other = Find(newName);
		// Only the spelling may change when it is the slot's own name.
		if (other is not null && !string.Equals(other, name, StringComparison.OrdinalIgnoreCase))
			return $"There is a layout called \"{other}\" already.";

		// Nothing to do, and nothing to log.
		if (name == newName)
			return null;

		using var _ = Log.Scope("Operation", LayoutFiles.NewOperation());
		// State first, so that a failure of the layout's rename can be undone.
		bool hasState = FileAccess.FileExists(LayoutFiles.StatePath(name));
		Error error = hasState
			? DirAccess.RenameAbsolute(LayoutFiles.StatePath(name), LayoutFiles.StatePath(newName))
			: Error.Ok;
		if (error != Error.Ok)
			return Failed("rename", LayoutFiles.StatePath(name), error);

		error = DirAccess.RenameAbsolute(LayoutFiles.LayoutPath(name), LayoutFiles.LayoutPath(newName));
		if (error != Error.Ok)
		{
			if (hasState)
				DirAccess.RenameAbsolute(LayoutFiles.StatePath(newName), LayoutFiles.StatePath(name));

			return Failed("rename", LayoutFiles.LayoutPath(name), error);
		}

		_data.Info("Renamed slot {Slot} to {NewSlot}", name, newName);
		return null;
	}

	public static string Delete(string name)
	{
		using var _ = Log.Scope("Operation", LayoutFiles.NewOperation());
		Error error = DirAccess.RemoveAbsolute(LayoutFiles.LayoutPath(name));
		if (error != Error.Ok)
			return Failed("delete", LayoutFiles.LayoutPath(name), error);

		string state = LayoutFiles.StatePath(name);
		if (FileAccess.FileExists(state) && DirAccess.RemoveAbsolute(state) != Error.Ok)
			_log.Warning("Could not remove {Path}", state);

		_data.Info("Deleted slot {Slot}", name);
		return null;
	}

	// Logs the failure and gives the user a message.
	private static string Failed(string what, string path, Error error)
	{
		_data.Error("Could not {What} {Path}: {Error}", what, path, error);
		return $"Could not {what} the layout ({error}). See the log.";
	}
}
