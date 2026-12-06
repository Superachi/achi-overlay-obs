using System.Runtime.CompilerServices;

// Sits before the caller info of every overload, so that an argument can never be taken
// for it: without it, Info("{A} {B}", "x", 12) would pass "x" and 12 as file and line.
public readonly struct LogGuard;

// Logs in one category. Each class makes its own: Log.For("Layout").
// The template is a constant, never interpolated: values go in as arguments.
// Nothing is built when the line is filtered out.
public sealed class Logger
{
	public string Category { get; }

	internal Logger(string category)
	{
		Category = category;
	}

	public void Debug(string template, LogGuard _ = default, [CallerFilePath] string file = "", [CallerLineNumber] int line = 0)
		=> Log.Write(LogLevel.Debug, Category, template, null, file, line);

	public void Debug(string template, object a, LogGuard _ = default, [CallerFilePath] string file = "", [CallerLineNumber] int line = 0)
		{ if (Passes(LogLevel.Debug)) Log.Write(LogLevel.Debug, Category, template, [a], file, line); }

	public void Debug(string template, object a, object b, LogGuard _ = default, [CallerFilePath] string file = "", [CallerLineNumber] int line = 0)
		{ if (Passes(LogLevel.Debug)) Log.Write(LogLevel.Debug, Category, template, [a, b], file, line); }

	public void Debug(string template, object a, object b, object c, LogGuard _ = default, [CallerFilePath] string file = "", [CallerLineNumber] int line = 0)
		{ if (Passes(LogLevel.Debug)) Log.Write(LogLevel.Debug, Category, template, [a, b, c], file, line); }

	public void Info(string template, LogGuard _ = default, [CallerFilePath] string file = "", [CallerLineNumber] int line = 0)
		=> Log.Write(LogLevel.Info, Category, template, null, file, line);

	public void Info(string template, object a, LogGuard _ = default, [CallerFilePath] string file = "", [CallerLineNumber] int line = 0)
		{ if (Passes(LogLevel.Info)) Log.Write(LogLevel.Info, Category, template, [a], file, line); }

	public void Info(string template, object a, object b, LogGuard _ = default, [CallerFilePath] string file = "", [CallerLineNumber] int line = 0)
		{ if (Passes(LogLevel.Info)) Log.Write(LogLevel.Info, Category, template, [a, b], file, line); }

	public void Info(string template, object a, object b, object c, LogGuard _ = default, [CallerFilePath] string file = "", [CallerLineNumber] int line = 0)
		{ if (Passes(LogLevel.Info)) Log.Write(LogLevel.Info, Category, template, [a, b, c], file, line); }

	public void Warning(string template, LogGuard _ = default, [CallerFilePath] string file = "", [CallerLineNumber] int line = 0)
		=> Log.Write(LogLevel.Warning, Category, template, null, file, line);

	public void Warning(string template, object a, LogGuard _ = default, [CallerFilePath] string file = "", [CallerLineNumber] int line = 0)
		{ if (Passes(LogLevel.Warning)) Log.Write(LogLevel.Warning, Category, template, [a], file, line); }

	public void Warning(string template, object a, object b, LogGuard _ = default, [CallerFilePath] string file = "", [CallerLineNumber] int line = 0)
		{ if (Passes(LogLevel.Warning)) Log.Write(LogLevel.Warning, Category, template, [a, b], file, line); }

	public void Warning(string template, object a, object b, object c, LogGuard _ = default, [CallerFilePath] string file = "", [CallerLineNumber] int line = 0)
		{ if (Passes(LogLevel.Warning)) Log.Write(LogLevel.Warning, Category, template, [a, b, c], file, line); }

	public void Error(string template, LogGuard _ = default, [CallerFilePath] string file = "", [CallerLineNumber] int line = 0)
		=> Log.Write(LogLevel.Error, Category, template, null, file, line);

	public void Error(string template, object a, LogGuard _ = default, [CallerFilePath] string file = "", [CallerLineNumber] int line = 0)
		{ if (Passes(LogLevel.Error)) Log.Write(LogLevel.Error, Category, template, [a], file, line); }

	public void Error(string template, object a, object b, LogGuard _ = default, [CallerFilePath] string file = "", [CallerLineNumber] int line = 0)
		{ if (Passes(LogLevel.Error)) Log.Write(LogLevel.Error, Category, template, [a, b], file, line); }

	public void Error(string template, object a, object b, object c, LogGuard _ = default, [CallerFilePath] string file = "", [CallerLineNumber] int line = 0)
		{ if (Passes(LogLevel.Error)) Log.Write(LogLevel.Error, Category, template, [a, b, c], file, line); }

	// Checked first, so no argument array is made for a line that is filtered out.
	private bool Passes(LogLevel level) => LogFilter.Allows(Category, level);
}
