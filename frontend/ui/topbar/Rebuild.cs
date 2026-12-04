using System;
using Godot;

// Closes the game and has restart-game.ps1 build and start it again. Windows only.
public static class Rebuild
{
	private const string Script = "res://scripts/run-game/restart-game.ps1";

	public static bool IsSupported => OperatingSystem.IsWindows();

	public static void Start(Node host)
	{
		string[] arguments =
		[
			"-NoProfile",
			"-File", ProjectSettings.GlobalizePath(Script),
			"-ProcessId", OS.GetProcessId().ToString(),
			"-GodotPath", OS.GetExecutablePath(),
			"-PauseOnFailure",
		];

		// Its own console window, and it keeps running after we quit.
		if (OS.CreateProcess("powershell.exe", arguments, openConsole: true) == -1)
		{
			Log.Warning("Could not start the rebuild script");
			return;
		}

		host.GetTree().Quit();
	}
}
