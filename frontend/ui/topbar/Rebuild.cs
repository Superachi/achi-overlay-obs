using System;
using System.Collections.Generic;
using Godot;

// Closes the game and has restart-game.ps1 start it again, rebuilt or not.
// Windows only.
public static class Rebuild
{
	private const string Script = "res://scripts/run-game/restart-game.ps1";

	public static bool IsSupported => OperatingSystem.IsWindows();

	// Without build, the last build is started again.
	// Returns false if the script could not be started, and we stay open.
	public static bool Start(Node host, bool build)
	{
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
			Log.Warning("Could not start the restart script");
			return false;
		}

		host.GetTree().Quit();
		return true;
	}
}
