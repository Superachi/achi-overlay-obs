using System.Collections.Generic;
using System.Linq;
using Godot;

// What happened while the overlay was used, such as a count, kept in user://state.cfg
// apart from the settings in the layout file. One section per widget id, filled and
// read by the widget's SaveState and LoadState. Not part of the edit history.
public static class WidgetState
{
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
			Log.Warning($"Could not read {Path}: {error}. Widgets start fresh.");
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
			error = file.Save(Path);
		}

		if (error != Error.Ok)
			Log.Warning($"Could not save the state of [{widget.Name}] to {Path}: {error}");
	}

	// Whether there is state under this id, so it isn't given to a new widget.
	public static bool Has(string id)
	{
		var file = new ConfigFile();
		return file.Load(Path) == Error.Ok && file.HasSection(id);
	}

	// Removes the state of every widget not named. False if that could not be saved,
	// and so old state is still there. A file we can't read is left alone.
	public static bool Prune(IReadOnlySet<string> keep)
	{
		var file = new ConfigFile();
		if (file.Load(Path) != Error.Ok)
			return true;

		string[] unused = file.GetSections().Where(section => !keep.Contains(section)).ToArray();
		if (unused.Length == 0)
			return true;

		foreach (string section in unused)
			file.EraseSection(section);

		Error error = file.Save(Path);
		if (error != Error.Ok)
			Log.Error($"Could not clean up {Path}: {error}");

		return error == Error.Ok;
	}
}
