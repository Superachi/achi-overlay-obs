using Godot;
using System;
using System.IO;
using System.Runtime.CompilerServices;

// The one place that logs, so the logic can be changed later.
// The compiler fills in "file" and "line": don't pass them yourself.
public static class Log
{
	private static string Format(string message, string file, int line)
	{
		return $"{DateTime.Now:HH:mm:ss} [{Path.GetFileName(file)}:{line}] {message}";
	}

	public static void Info(string message,
		[CallerFilePath] string file = "", [CallerLineNumber] int line = 0)
	{
		GD.Print(Format(message, file, line));
	}

	public static void Warning(string message,
		[CallerFilePath] string file = "", [CallerLineNumber] int line = 0)
	{
		GD.PushWarning(Format(message, file, line));
	}

	public static void Error(string message,
		[CallerFilePath] string file = "", [CallerLineNumber] int line = 0)
	{
		GD.PushError(Format(message, file, line));
	}
}
