using Godot;

// Which version this is. Set in project.godot by scripts/release/new-release.ps1.
// Has no logger: the log file reads it while it holds the log's lock.
public static class AppVersion
{
	// Empty when no version is set.
	public static string Number =>
		ProjectSettings.GetSetting("application/config/version", "").AsString();

	// A released or exported build, not one run from the project folder.
	public static bool IsExport => OS.HasFeature("template");

	public static string Describe()
	{
		string number = Number == "" ? "unknown" : Number;
		return IsExport ? number : $"{number} (development)";
	}
}
