using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

// Turns soft deletes into real ones: removes the sections marked deleted from
// the layout file, and our copies of their images. Run at the start and end of
// a session, when there is no history that could bring them back.
public static class LayoutCleanup
{
	public static void Run()
	{
		var file = new ConfigFile();
		// No file, or one we can't read, is left alone.
		if (file.Load(LayoutLoader.Path) != Error.Ok)
			return;

		string[] deleted = file.GetSections()
			.Where(section => file.GetValue(section, "deleted", false).AsBool())
			.ToArray();
		if (deleted.Length == 0)
			return;

		string[] images = deleted.Select(section => ImageOf(file, section)).ToArray();
		foreach (string section in deleted)
			file.EraseSection(section);

		Error error = file.Save(LayoutLoader.Path);
		if (error != Error.Ok)
		{
			// The sections are still there, so their images have to stay too.
			Log.Error($"Could not clean up {LayoutLoader.Path}: {error}");
			return;
		}

		Log.Info($"Removed for good: {string.Join(", ", deleted)}");
		RemoveUnused(images, file);
	}

	private static string ImageOf(ConfigFile file, string section)
	{
		return file.GetValue(section, "file", "").AsString();
	}

	// Keeps images that a remaining widget still uses.
	private static void RemoveUnused(IEnumerable<string> images, ConfigFile file)
	{
		// Windows file names don't care about case.
		var used = file.GetSections()
			.Select(section => ImageOf(file, section))
			.ToHashSet(StringComparer.OrdinalIgnoreCase);

		foreach (string image in images.Distinct(StringComparer.OrdinalIgnoreCase))
		{
			// Only a plain file name, so nothing outside our folder is ever removed.
			if (image == "" || image != image.GetFile() || used.Contains(image))
				continue;

			string path = ImageWidget.Folder + image;
			if (!FileAccess.FileExists(path))
				continue;

			Error error = DirAccess.RemoveAbsolute(path);
			if (error != Error.Ok)
				Log.Warning($"Could not remove \"{path}\": {error}");
		}
	}
}
