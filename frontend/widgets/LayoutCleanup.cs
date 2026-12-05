using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

// Turns soft deletes into real ones: removes the sections marked deleted from
// the layout file, our copies of their images, and sounds no widget uses. Run at
// the start and end of a session, when there is no history that could bring them back.
public static class LayoutCleanup
{
	// Set once there was no readable layout. A default one may be written after
	// that, which names none of the sounds, so they are kept until the next session.
	private static bool _keepSounds;

	public static void Run()
	{
		var file = new ConfigFile();
		// No file, or one we can't read, is left alone, and so are all stored files:
		// they would look unused.
		if (file.Load(LayoutLoader.Path) != Error.Ok)
		{
			_keepSounds = true;
			return;
		}

		string[] deleted = file.GetSections()
			.Where(section => file.GetValue(section, "deleted", false).AsBool())
			.ToArray();
		if (deleted.Length == 0)
		{
			// A replaced sound leaves no deleted widget.
			RemoveUnusedSounds(file);
			return;
		}

		string[] images = deleted.SelectMany(section => ImagesOf(file, section)).ToArray();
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
		RemoveUnusedSounds(file);
	}

	// An image widget's file, or a sprite sheet's.
	private static string[] ImagesOf(ConfigFile file, string section)
	{
		return [file.GetValue(section, "file", "").AsString(), file.GetValue(section, "sprite", "").AsString()];
	}

	// Keeps images that a remaining widget still uses.
	private static void RemoveUnused(IEnumerable<string> images, ConfigFile file)
	{
		HashSet<string> used = Used(file, "file");
		used.UnionWith(Used(file, "sprite"));

		foreach (string image in images.Distinct(StringComparer.OrdinalIgnoreCase))
		{
			// Only a plain file name, so nothing outside our folder is ever removed.
			if (image == "" || image != image.GetFile() || used.Contains(image))
				continue;

			Remove(ImageWidget.Folder + image);
		}
	}

	// Every file in the sounds folder that no remaining widget names.
	private static void RemoveUnusedSounds(ConfigFile file)
	{
		if (_keepSounds || !DirAccess.DirExistsAbsolute(Sounds.Folder))
			return;

		// Every key a widget saves a sound under.
		HashSet<string> used = Used(file, "sound");
		used.UnionWith(Used(file, "letter_sound"));
		foreach (string sound in DirAccess.GetFilesAt(Sounds.Folder))
		{
			if (!used.Contains(sound))
				Remove(Sounds.Folder + sound);
		}
	}

	// The file names any widget has under that key.
	private static HashSet<string> Used(ConfigFile file, string key)
	{
		// Windows file names don't care about case.
		return file.GetSections()
			.Where(section => file.HasSectionKey(section, key))
			.Select(section => file.GetValue(section, key).AsString())
			.ToHashSet(StringComparer.OrdinalIgnoreCase);
	}

	private static void Remove(string path)
	{
		if (!FileAccess.FileExists(path))
			return;

		Error error = DirAccess.RemoveAbsolute(path);
		if (error != Error.Ok)
			Log.Warning($"Could not remove \"{path}\": {error}");
	}
}
