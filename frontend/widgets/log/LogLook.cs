using System;
using System.Collections.Generic;
using Godot;

// What the log widget shows of each line, and in which colours. Only the widget's
// view: the output, the file and the search still have every part. A Godot object,
// so the edit history can change its properties by name.
public partial class LogLook : RefCounted
{
	// The parts in front of the message. All shown, as the log always was.
	public bool ShowTime { get; set; } = true;
	public bool ShowLevel { get; set; } = true;
	public bool ShowCategory { get; set; } = true;
	public bool ShowFile { get; set; } = true;
	public bool ShowLine { get; set; } = true;

	public Color DebugColour { get; set; } = new(0.6f, 0.6f, 0.65f);
	public Color InfoColour { get; set; } = new(0.875f, 0.875f, 0.875f);
	public Color WarningColour { get; set; } = new(1, 0.8f, 0.2f);
	public Color ErrorColour { get; set; } = new(1, 0.35f, 0.3f);

	public Color ColourOf(LogLevel level) => level switch
	{
		LogLevel.Debug => DebugColour,
		LogLevel.Info => InfoColour,
		LogLevel.Warning => WarningColour,
		_ => ErrorColour
	};

	// The line as the widget shows it: the chosen parts, then the message.
	public string Format(LogLine line)
	{
		var parts = new List<string>();
		if (ShowTime)
			parts.Add($"{line.Time:HH:mm:ss}");
		if (ShowLevel)
			parts.Add(LogLine.Tag(line.Level));
		if (ShowCategory)
			parts.Add(line.Category);

		if (ShowFile && ShowLine)
			parts.Add($"[{line.File}:{line.SourceLine}]");
		else if (ShowFile)
			parts.Add($"[{line.File}]");
		else if (ShowLine)
			parts.Add($"[line {line.SourceLine}]");

		// One paragraph per line, so the cap on shown lines counts lines.
		parts.Add(line.Message.ReplaceLineEndings(" "));
		return string.Join(' ', parts);
	}

	// Changes whenever the look does, to notice undo and redo.
	public int Signature() => HashCode.Combine(ShowTime, ShowLevel, ShowCategory, ShowFile,
		ShowLine, HashCode.Combine(DebugColour, InfoColour, WarningColour, ErrorColour));

	public void Load(ConfigFile file, string section, string prefix)
	{
		bool Get(string key, bool fallback) => file.GetValue(section, $"{prefix}_{key}", fallback).AsBool();
		Color GetColour(string key, Color fallback) =>
			file.GetValue(section, $"{prefix}_{key}", fallback).AsColor();

		ShowTime = Get("show_time", ShowTime);
		ShowLevel = Get("show_level", ShowLevel);
		ShowCategory = Get("show_category", ShowCategory);
		ShowFile = Get("show_file", ShowFile);
		ShowLine = Get("show_line", ShowLine);
		DebugColour = GetColour("debug_colour", DebugColour);
		InfoColour = GetColour("info_colour", InfoColour);
		WarningColour = GetColour("warning_colour", WarningColour);
		ErrorColour = GetColour("error_colour", ErrorColour);
	}

	public void Save(ConfigFile file, string section, string prefix)
	{
		file.SetValue(section, $"{prefix}_show_time", ShowTime);
		file.SetValue(section, $"{prefix}_show_level", ShowLevel);
		file.SetValue(section, $"{prefix}_show_category", ShowCategory);
		file.SetValue(section, $"{prefix}_show_file", ShowFile);
		file.SetValue(section, $"{prefix}_show_line", ShowLine);
		file.SetValue(section, $"{prefix}_debug_colour", DebugColour);
		file.SetValue(section, $"{prefix}_info_colour", InfoColour);
		file.SetValue(section, $"{prefix}_warning_colour", WarningColour);
		file.SetValue(section, $"{prefix}_error_colour", ErrorColour);
	}
}
