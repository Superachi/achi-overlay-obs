using Godot;

// A one-time note that edit mode was on when the overlay restarted itself.
public static class EditModeNote
{
	private static readonly Logger _log = Log.For("Window");

	private const string Path = "user://edit_mode_on";

	public static void Leave()
	{
		// The file being there is the note, so it stays empty.
		using var file = FileAccess.Open(Path, FileAccess.ModeFlags.Write);
		if (file is null)
			_log.Warning("Could not write {Path}: {Error}", Path, FileAccess.GetOpenError());
	}

	// Whether there was a note. It is removed, so it only counts once.
	public static bool Take()
	{
		if (!FileAccess.FileExists(Path))
			return false;

		Error error = DirAccess.RemoveAbsolute(Path);
		if (error != Error.Ok)
			_log.Warning("Could not remove {Path}: {Error}", Path, error);

		return true;
	}
}
