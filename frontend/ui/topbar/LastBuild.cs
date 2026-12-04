using System;
using System.Globalization;
using System.IO;
using Godot;

// When the code was last built, so you can tell whether a restart is enough.
// Read from the built file, which a build only rewrites if code changed.
public static class LastBuild
{
	// Where Godot builds to, and what Restart starts.
	private const string Folder = "res://.godot/mono/temp/bin/Debug/";

	// Such as "Last build: 14:32, 12 minutes ago."
	public static string Describe()
	{
		string name = ProjectSettings.GetSetting("dotnet/project/assembly_name").AsString();
		string path = ProjectSettings.GlobalizePath($"{Folder}{name}.dll");

		if (!File.Exists(path))
			return "Last build: unknown.";

		DateTime built = File.GetLastWriteTime(path);
		// The date is only needed when it isn't today.
		string format = built.Date == DateTime.Today ? "HH:mm" : "d MMM HH:mm";

		return $"Last build: {built.ToString(format, CultureInfo.InvariantCulture)}, {Ago(DateTime.Now - built)}.";
	}

	private static string Ago(TimeSpan time)
	{
		if (time.TotalMinutes < 1)
			return "just now";
		if (time.TotalHours < 1)
			return Count((int)time.TotalMinutes, "minute");
		if (time.TotalDays < 1)
			return Count((int)time.TotalHours, "hour");

		return Count((int)time.TotalDays, "day");
	}

	private static string Count(int number, string unit)
	{
		return $"{number} {unit}{(number == 1 ? "" : "s")} ago";
	}
}
