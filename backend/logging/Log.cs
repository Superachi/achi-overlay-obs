using Godot;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;

// The one place that logs, so the logic can be changed later. Safe to call from any thread.
//
//   Log.Info("text")                       an old-style call: category App, no properties
//   private static readonly Logger _log = Log.For("Layout");
//   _log.Info("Saved slot {Slot} with {Count} widgets", name, count);
//
// The compiler fills in "file" and "line": don't pass them yourself.
public static class Log
{
	public const string DefaultCategory = "App";

	private const int Kept = 1000;
	private static readonly object Lock = new();
	private static readonly Queue<LogLine> _recent = new();

	// The categories the game logs in, so the switches list them before their classes have
	// run. A new category works without being added here, but only shows once it logs.
	private static readonly HashSet<string> _categories = [
		DefaultCategory, LogFilter.DataCategory,
		"Audio", "Chat", "Config", "Edit", "Font", "Image", "Layout", "Log", "Microphone", "Notify", "Rotator", "Twitch", "Window", "WindowTitle",
	];

	// Raised for every new line, on the thread that logged it.
	public static event Action<LogLine> Added;

	// The last lines, oldest first, for whoever starts listening late.
	public static IReadOnlyCollection<LogLine> Recent
	{
		get { lock (Lock) return _recent.ToArray(); }
	}

	// The known categories and every one that has a logger so far, sorted.
	public static string[] Categories
	{
		get { lock (Lock) return _categories.Order(StringComparer.Ordinal).ToArray(); }
	}

	public static Logger For(string category)
	{
		lock (Lock)
			_categories.Add(category);

		return new Logger(category);
	}

	// Starts a scope: every line logged until it is disposed gets this property.
	public static LogScope Scope(string name, object value) => new(name, value);

	// Marks a value that must not be written: it shows as *** and is never stored.
	public static LogSecret Secret(object value) => new();

	public static void Info(string message,
		LogGuard _ = default, [CallerFilePath] string file = "", [CallerLineNumber] int line = 0)
	{
		Write(LogLevel.Info, DefaultCategory, message, null, file, line);
	}

	public static void Warning(string message,
		LogGuard _ = default, [CallerFilePath] string file = "", [CallerLineNumber] int line = 0)
	{
		Write(LogLevel.Warning, DefaultCategory, message, null, file, line);
	}

	public static void Error(string message,
		LogGuard _ = default, [CallerFilePath] string file = "", [CallerLineNumber] int line = 0)
	{
		Write(LogLevel.Error, DefaultCategory, message, null, file, line);
	}

	// Called by Logger. Builds nothing when the line is filtered out.
	internal static void Write(LogLevel level, string category, string template,
		object[] args, string file, int sourceLine)
	{
		if (!LogFilter.Allows(category, level))
			return;

		(string message, Dictionary<string, object> properties) = LogTemplate.Render(template, args);
		LogScope.AddTo(properties);

		DateTime now = DateTime.Now;
		string fileName = Path.GetFileName(file);
		string text = $"{now:HH:mm:ss} {LogLine.Tag(level)} {category} [{fileName}:{sourceLine}] {message}";
		var line = new LogLine(level, category, template, properties, text, now,
			message, fileName, sourceLine);

		Print(level, text);
		Keep(line);
		Added?.Invoke(line);
	}

	private static void Print(LogLevel level, string text)
	{
		switch (level)
		{
			case LogLevel.Warning: GD.PushWarning(text); break;
			case LogLevel.Error: GD.PushError(text); break;
			default: GD.Print(text); break;
		}
	}

	private static void Keep(LogLine line)
	{
		// One at a time, so the buffer and the file stay in order.
		lock (Lock)
		{
			_recent.Enqueue(line);
			if (_recent.Count > Kept)
				_recent.Dequeue();

			LogFile.Write(line);
		}
	}
}
