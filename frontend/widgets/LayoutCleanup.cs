using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

// Turns soft deletes into real ones: removes the sections marked deleted from
// the layout file, the state of widgets that are gone, and our copies of images, sounds and fonts that no widget uses.
// Run at the start and end of a session, when there is no history that could bring
// them back.
public static class LayoutCleanup
{
	private static readonly Logger _log = Log.For("Layout");
	// Removing anything the user made is always on record.
	private static readonly Logger _data = Log.For(LogFilter.DataCategory);

	// The keys a widget saves a file under, per folder. A key starting with "*" matches
	// any key ending the same, so a new widget's "banner_image" needs no entry here.
	// A file under any other key is removed as unused.
	private static readonly (string Folder, string[] Keys)[] Stored = [
		(ImageWidget.Folder, new[] { "file", "*_image", "sprite", "*_sprite" }),
		(Sounds.Folder, new[] { "sound", "*_sound" }),
		(Fonts.Folder, new[] { "*_font" }),
	];

	// Set once there was no readable layout. A default one may be written after
	// that, which names none of the files, so they are kept until the next session.
	private static bool _keepFiles;

	public static void Run()
	{
		var file = new ConfigFile();
		// No file, or one we can't read, is left alone, and so are all stored files:
		// they would look unused.
		if (file.Load(LayoutLoader.Path) != Error.Ok)
		{
			_keepFiles = true;
			return;
		}

		string[] deleted = file.GetSections()
			.Where(section => file.GetValue(section, "deleted", false).AsBool())
			.ToArray();
		// State first: an id is free again once its section is gone, and a new widget
		// must not get the old one's state. If that fails, the sections stay for now.
		if (!WidgetState.Prune(file.GetSections().Except(deleted).ToHashSet()))
			return;

		if (deleted.Length > 0)
		{
			foreach (string section in deleted)
				file.EraseSection(section);

			Error error = file.Save(LayoutLoader.Path);
			if (error != Error.Ok)
			{
				// The sections are still there, so their files have to stay too.
				_log.Error("Could not clean up {Path}: {Error}", LayoutLoader.Path, error);
				return;
			}

			_data.Info("Removed for good: {Widgets}", string.Join(", ", deleted));
		}

		// Also after a replaced file, which leaves no deleted widget.
		foreach ((string folder, string[] keys) in Stored)
			RemoveUnused(folder, Used(file, keys));
	}

	// Every file in the folder that no remaining widget names.
	private static void RemoveUnused(string folder, HashSet<string> used)
	{
		if (_keepFiles || !DirAccess.DirExistsAbsolute(folder))
			return;

		foreach (string name in DirAccess.GetFilesAt(folder))
		{
			if (!used.Contains(name))
				Remove(folder + name);
		}
	}

	// The file names any widget has under one of the keys.
	private static HashSet<string> Used(ConfigFile file, string[] keys)
	{
		var used = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		foreach (string section in file.GetSections())
		{
			foreach (string key in file.GetSectionKeys(section).Where(key => Matches(key, keys)))
				used.Add(file.GetValue(section, key).AsString());
		}

		return used;
	}

	private static bool Matches(string key, string[] keys)
	{
		return keys.Any(pattern => pattern.StartsWith('*')
			? key.EndsWith(pattern[1..])
			: key == pattern);
	}

	private static void Remove(string path)
	{
		if (!FileAccess.FileExists(path))
			return;

		Error error = DirAccess.RemoveAbsolute(path);
		if (error != Error.Ok)
			_log.Warning("Could not remove \"{Path}\": {Error}", path, error);
		else
			_data.Info("Removed unused file {Path}", path);
	}
}
