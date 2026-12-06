using Godot;

// The game's own copies of images and sounds, so moving the original doesn't break
// the layout.
public static class FileStore
{
	private static readonly Logger _log = Log.For("Layout");

	// Returns the stored file's name, or null if copying failed. A file of the same
	// name with the same content is used as it is. Nothing is overwritten:
	// a different "cat.png" becomes "cat_2.png".
	public static string CopyIn(string source, string folder)
	{
		DirAccess.MakeDirRecursiveAbsolute(folder);

		string name = source.GetFile().GetBaseName();
		string extension = source.GetExtension();
		string fileName = $"{name}.{extension}";
		// Empty if the source can't be read, which then matches nothing.
		string content = FileAccess.GetMd5(source);

		for (int number = 2; FileAccess.FileExists(folder + fileName); number++)
		{
			if (content != "" && FileAccess.GetMd5(folder + fileName) == content)
				return fileName;

			fileName = $"{name}_{number}.{extension}";
		}

		Error error = DirAccess.CopyAbsolute(source, folder + fileName);
		if (error != Error.Ok)
		{
			// The file name only: the folder may have the user's name in it.
			_log.Error("Could not copy \"{File}\": {Error}", source.GetFile(), error);
			return null;
		}

		return fileName;
	}
}
