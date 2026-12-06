using System.Collections.Generic;
using System.Linq;
using Godot;

// What happened while the overlay was used, such as a count, kept in user://state.cfg
// apart from the settings in the layout file. One section per widget id, filled and
// read by the widget's SaveState and LoadState. Not part of the edit history.
public static class WidgetState
{
	private static readonly Logger _log = Log.For("Layout");

	private const string Path = "user://state.cfg";

	// Gives loaded widgets their state back. Without it they start fresh.
	public static void Restore(IEnumerable<OverlayWidget> widgets)
	{
		var file = new ConfigFile();
		Error error = file.Load(Path);

		// Normal until a widget first has something to keep.
		if (error == Error.FileNotFound)
			return;

		if (error != Error.Ok)
		{
			_log.Warning("Could not read {Path}: {Error}. Widgets start fresh.", Path, error);
			return;
		}

		foreach (OverlayWidget widget in widgets)
			widget.LoadState(file);
	}

	// Adds or updates one widget's section, keeping the others.
	public static void Save(OverlayWidget widget)
	{
		var file = new ConfigFile();
		Error error = file.Load(Path);

		// Don't overwrite a file we couldn't read.
		if (error == Error.Ok || error == Error.FileNotFound)
		{
			widget.SaveState(file);
			error = Write(file);
		}

		if (error != Error.Ok)
			_log.Warning("Could not save the state of [{Widget}] to {Path}: {Error}", widget.Name, Path, error);
	}

	// Whether there is state under this id, so it isn't given to a new widget.
	public static bool Has(string id)
	{
		var file = new ConfigFile();
		return file.Load(Path) == Error.Ok && file.HasSection(id);
	}

	// Removes the state of every widget not named. False if that could not be done,
	// and so old state may still be there. A file we can't read is left alone.
	public static bool Prune(IReadOnlySet<string> keep)
	{
		var file = new ConfigFile();
		Error error = file.Load(Path);
		if (error == Error.FileNotFound)
			return true;

		if (error != Error.Ok)
		{
			_log.Warning("Could not read {Path}: {Error}. Deleted widgets are kept for now.", Path, error);
			return false;
		}

		string[] unused = file.GetSections().Where(section => !keep.Contains(section)).ToArray();
		if (unused.Length == 0)
			return true;

		foreach (string section in unused)
			file.EraseSection(section);

		error = Write(file);
		if (error != Error.Ok)
			_log.Error("Could not clean up {Path}: {Error}", Path, error);

		return error == Error.Ok;
	}

	// Through a second file that then takes the real one's place, so a crash while
	// writing can't leave it cut off.
	private static Error Write(ConfigFile file)
	{
		const string temporary = Path + ".tmp";

		Error error = file.Save(temporary);
		return error == Error.Ok ? DirAccess.RenameAbsolute(temporary, Path) : error;
	}
}
