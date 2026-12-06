using System;
using System.Collections.Generic;

public enum LogLevel { Debug, Info, Warning, Error }

// One line of the log. Text is what the output and the widget show: the time, where
// it came from and the message. Template and Properties are what the file keeps.
public record LogLine(LogLevel Level, string Category, string Template,
	IReadOnlyDictionary<string, object> Properties, string Text, DateTime Time);
