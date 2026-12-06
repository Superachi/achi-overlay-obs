using System;
using System.Collections.Generic;

public enum LogLevel { Debug, Info, Warning, Error }

// One line of the log. Text is what the output shows and the search reads: the time,
// level, category, where it came from and the message. The parts are kept too, so the
// log widget can show only some of them. Template and Properties are what the file keeps.
public record LogLine(LogLevel Level, string Category, string Template,
	IReadOnlyDictionary<string, object> Properties, string Text, DateTime Time,
	string Message, string File, int SourceLine)
{
	// Three letters, so lines line up.
	public static string Tag(LogLevel level) => level switch
	{
		LogLevel.Debug => "DBG",
		LogLevel.Info => "INF",
		LogLevel.Warning => "WRN",
		_ => "ERR",
	};
}
