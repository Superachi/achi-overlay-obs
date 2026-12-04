using Godot;

// The game's own copies of images, so moving the original doesn't break the layout.
public static class ImageStore
{
	public const string Folder = "user://images/";

	// Returns the copy's file name, or null if copying failed.
	// Existing files are never overwritten: "cat.png" becomes "cat_2.png".
	public static string CopyIn(string source)
	{
		DirAccess.MakeDirRecursiveAbsolute(Folder);

		string name = source.GetFile().GetBaseName();
		string extension = source.GetExtension();
		string fileName = $"{name}.{extension}";

		for (int number = 2; FileAccess.FileExists(Folder + fileName); number++)
			fileName = $"{name}_{number}.{extension}";

		Error error = DirAccess.CopyAbsolute(source, Folder + fileName);
		if (error != Error.Ok)
		{
			Log.Error($"Could not copy \"{source}\": {error}");
			return null;
		}

		return fileName;
	}
}
