using Godot;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;

// Appends every logged line to user://logs/overlay-YYYY-MM-DD.jsonl, one JSON object
// per line, in the shape of Seq's CLEF: "@t" (UTC time), "@mt" (message template) and
// "@l" (level), then the properties, Category, Session and Version.
// Called by Log with its lock held, so lines never mix.
public static class LogFile
{
	private const string Folder = "user://logs";
	private const string Prefix = "overlay-";
	private const string Extension = ".jsonl";
	// Files kept, the newest ones.
	private const int KeptFiles = 7;

	// Tells the lines of one run apart.
	private static readonly string Session = Guid.NewGuid().ToString("N")[..8];
	private static readonly string Version = FindVersion();
	private static readonly Logger _log = Log.For("Log");
	private static readonly Logger _data = Log.For(LogFilter.DataCategory);

	private static string _folder;
	private static bool _failed;

	// Removes the oldest files. Called once, at start.
	public static void Start()
	{
		string[] files = Directory.Exists(FolderPath()) ? Directory.GetFiles(FolderPath(), Prefix + "*" + Extension) : [];

		// The date is in the name, so name order is age order.
		foreach (string old in files.Order(StringComparer.Ordinal).SkipLast(KeptFiles))
		{
			try
			{
				File.Delete(old);
				_data.Info("Removed old log file {File}", Path.GetFileName(old));
			}
			catch (Exception e)
			{
				_log.Warning("Could not remove old log file {File}: {Reason}", Path.GetFileName(old), e.Message);
			}
		}

		_log.Info("Logging to {Folder}, session {Session}", Folder, Session);
	}

	public static void Write(LogLine line)
	{
		if (_failed)
			return;

		try
		{
			Directory.CreateDirectory(FolderPath());
			string file = Path.Combine(FolderPath(), $"{Prefix}{line.Time:yyyy-MM-dd}{Extension}");

			// Sharing allowed, so a second instance doesn't stop the first.
			using var stream = new FileStream(file, FileMode.Append, System.IO.FileAccess.Write, FileShare.ReadWrite);
			byte[] bytes = Encoding.UTF8.GetBytes(ToJson(line) + "\n");
			stream.Write(bytes);
			// Closing flushes it, so a crash loses nothing.
		}
		catch (Exception e)
		{
			// Once, and only to the output: logging this would come back here.
			_failed = true;
			GD.PushWarning($"Log file disabled: {e.Message}");
		}
	}

	private static string FindVersion()
	{
		string version = ProjectSettings.GetSetting("application/config/version", "").AsString();
		return version != "" ? version : typeof(Log).Assembly.GetName().Version?.ToString() ?? "dev";
	}

	private static string FolderPath() => _folder ??= ProjectSettings.GlobalizePath(Folder);

	private static string ToJson(LogLine line)
	{
		using var stream = new MemoryStream();
		using (var json = new Utf8JsonWriter(stream))
		{
			json.WriteStartObject();
			json.WriteString("@t", line.Time.ToUniversalTime().ToString("O"));
			json.WriteString("@mt", line.Template);
			json.WriteString("@l", line.Level == LogLevel.Info ? "Information" : line.Level.ToString());

			var fields = new Dictionary<string, object>(line.Properties)
			{
				["Category"] = line.Category,
				["Session"] = Session,
				["Version"] = Version,
			};
			foreach ((string name, object value) in fields)
				WriteProperty(json, name, value);

			json.WriteEndObject();
		}

		return Encoding.UTF8.GetString(stream.ToArray());
	}

	private static void WriteProperty(Utf8JsonWriter json, string name, object value)
	{
		switch (value)
		{
			case null: json.WriteNull(name); break;
			case bool b: json.WriteBoolean(name, b); break;
			case double d when double.IsFinite(d): json.WriteNumber(name, d); break;
			case float f when float.IsFinite(f): json.WriteNumber(name, f); break;
			case decimal m: json.WriteNumber(name, m); break;
			case long or int or short or byte or uint or ulong:
				json.WriteNumber(name, Convert.ToDecimal(value)); break;
			default: json.WriteString(name, value.ToString()); break;
		}
	}
}
