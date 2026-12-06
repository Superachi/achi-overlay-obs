using System;
using System.Collections.Generic;
using Godot;

// Closes the game and starts it again. A local dev build uses restart-game.ps1,
// which can rebuild first; an exported game restarts itself.
// Windows only.
public static class Rebuild
{
	private static readonly Logger _log = Log.For("Window");

	private const string Script = "res://scripts/run-game/restart-game.ps1";

	public static bool IsSupported => OperatingSystem.IsWindows();

	// An exported game has no project folder: no script, and nothing to rebuild.
	public static bool IsExport => OS.HasFeature("template");

	// Without build, the last build is started again. An export ignores build.
	// Returns false if the script could not be started, and we stay open.
	public static bool Start(Node host, bool build)
	{
		if (IsExport)
		{
			OS.SetRestartOnExit(true, OS.GetCmdlineArgs());
			host.GetTree().Quit();
			return true;
		}

		List<string> arguments =
		[
			"-NoProfile",
			"-File", ProjectSettings.GlobalizePath(Script),
			"-ProcessId", OS.GetProcessId().ToString(),
			"-GodotPath", OS.GetExecutablePath(),
			"-PauseOnFailure",
		];

		if (!build)
			arguments.Add("-NoBuild");

		// Its own console window, and it keeps running after we quit.
		if (OS.CreateProcess("powershell.exe", arguments.ToArray(), openConsole: true) == -1)
		{
			_log.Warning("Could not start the restart script");
			return false;
		}

		host.GetTree().Quit();
		return true;
	}
}
