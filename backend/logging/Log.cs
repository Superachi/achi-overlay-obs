using Godot;
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;

public enum LogLevel { Info, Warning, Error }

public record LogLine(LogLevel Level, string Text);

// The one place that logs, so the logic can be changed later.
// The compiler fills in "file" and "line": don't pass them yourself.
public static class Log
{
	private const int Kept = 100;
	private static readonly Queue<LogLine> _recent = new();

	// Raised for every new line.
	public static event Action<LogLine> Added;

	// The last lines, oldest first, for whoever starts listening late.
	public static IReadOnlyCollection<LogLine> Recent => _recent;

	private static void Keep(LogLevel level, string text)
	{
		var line = new LogLine(level, text);
		_recent.Enqueue(line);
		if (_recent.Count > Kept)
			_recent.Dequeue();

		Added?.Invoke(line);
	}

	private static string Format(string message, string file, int line)
	{
		return $"{DateTime.Now:HH:mm:ss} [{Path.GetFileName(file)}:{line}] {message}";
	}

	public static void Info(string message,
		[CallerFilePath] string file = "", [CallerLineNumber] int line = 0)
	{
		string text = Format(message, file, line);
		GD.Print(text);
		Keep(LogLevel.Info, text);
	}

	public static void Warning(string message,
		[CallerFilePath] string file = "", [CallerLineNumber] int line = 0)
	{
		string text = Format(message, file, line);
		GD.PushWarning(text);
		Keep(LogLevel.Warning, text);
	}

	public static void Error(string message,
		[CallerFilePath] string file = "", [CallerLineNumber] int line = 0)
	{
		string text = Format(message, file, line);
		GD.PushError(text);
		Keep(LogLevel.Error, text);
	}
}
