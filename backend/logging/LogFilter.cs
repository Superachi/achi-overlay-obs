using System;
using System.Collections.Generic;

// Which lines are logged. Switches only affect Debug and Info: warnings and errors
// always pass, and so do the Info lines of the Data category, which is the trail of
// changes to the user's data.
public static class LogFilter
{
	public const string DataCategory = "Data";

	private static readonly object Lock = new();
	private static readonly HashSet<string> Disabled = [];
	private static LogLevel _minLevel = LogLevel.Info;

	// Raised on the thread that made the change.
	public static event Action Changed;

	public static LogLevel MinLevel
	{
		get { lock (Lock) return _minLevel; }
	}

	public static bool Allows(string category, LogLevel level)
	{
		if (level >= LogLevel.Warning || (category == DataCategory && level >= LogLevel.Info))
			return true;

		lock (Lock)
			return level >= _minLevel && !Disabled.Contains(category);
	}

	public static bool IsEnabled(string category)
	{
		lock (Lock)
			return !Disabled.Contains(category);
	}

	// The categories that are switched off.
	public static string[] DisabledCategories()
	{
		lock (Lock)
		{
			var list = new List<string>(Disabled);
			list.Sort(StringComparer.Ordinal);
			return list.ToArray();
		}
	}

	public static void SetEnabled(string category, bool enabled)
	{
		lock (Lock)
		{
			if (!(enabled ? Disabled.Remove(category) : Disabled.Add(category)))
				return;
		}

		Changed?.Invoke();
	}

	public static void SetMinLevel(LogLevel level)
	{
		lock (Lock)
		{
			if (_minLevel == level)
				return;

			_minLevel = level;
		}

		Changed?.Invoke();
	}

	// Sets the switches without raising Changed, for loading the saved ones.
	public static void Load(LogLevel level, IEnumerable<string> disabled)
	{
		lock (Lock)
		{
			_minLevel = level;
			Disabled.Clear();
			Disabled.UnionWith(disabled);
		}
	}
}
