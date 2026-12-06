using Godot;

// Where the layout files are and how they are copied. The only place that knows the
// folder (see LayoutSlots for the slots themselves).
//
//   user://layouts/autosave.cfg        the layout, written on every change
//   user://layouts/autosave.state.cfg  its widget state
//   user://layouts/autosave.bak.cfg    the autosave from before the last load (and .bak.state.cfg)
//   user://layouts/<slot>.cfg          a manual slot (and <slot>.state.cfg)
public static class LayoutFiles
{
	private static readonly Logger _log = Log.For("Layout");

	public const string Folder = "user://layouts/";
	public const string Autosave = "autosave";
	private const string Layout = ".cfg";
	private const string State = ".state.cfg";

	public static string AutosavePath => LayoutPath(Autosave);
	public static string AutosaveStatePath => StatePath(Autosave);
	public static string BackupPath => Folder + Autosave + ".bak.cfg";
	public static string BackupStatePath => Folder + Autosave + ".bak.state.cfg";

	public static string LayoutPath(string name) => Folder + name + Layout;
	public static string StatePath(string name) => Folder + name + State;

	// Whether a file in the folder is a layout, rather than a state or backup file.
	public static bool IsLayoutFile(string file)
	{
		return file.EndsWith(Layout) && !file.EndsWith(State) && !file.EndsWith(".bak.cfg");
	}

	public static void EnsureFolder()
	{
		if (DirAccess.DirExistsAbsolute(Folder))
			return;

		Error error = DirAccess.MakeDirRecursiveAbsolute(Folder);
		if (error != Error.Ok)
			_log.Error("Could not create {Path}: {Error}", Folder, error);
	}

	// Through a second file that then takes the real one's place, so a crash while
	// writing can't leave it cut off.
	public static Error Write(ConfigFile file, string path)
	{
		string temporary = path + ".tmp";

		Error error = file.Save(temporary);
		return error == Error.Ok ? DirAccess.RenameAbsolute(temporary, path) : error;
	}

	// Copies a file the same way. A missing source is an error, not a copy.
	public static Error Copy(string from, string to)
	{
		string temporary = to + ".tmp";

		Error error = DirAccess.CopyAbsolute(from, temporary);
		return error == Error.Ok ? DirAccess.RenameAbsolute(temporary, to) : error;
	}

	// Gives the state file of a slot the state of another, or none if it has none.
	public static Error CopyState(string from, string to)
	{
		if (FileAccess.FileExists(from))
			return Copy(from, to);

		return FileAccess.FileExists(to) ? DirAccess.RemoveAbsolute(to) : Error.Ok;
	}

	// A short id to find the lines of one operation by.
	public static string NewOperation() => System.Guid.NewGuid().ToString("N")[..4];
}
