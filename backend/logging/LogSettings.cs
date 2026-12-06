using System;

// Connects the log's switches to the [log] section of config.cfg: loads them at
// start and saves every change.
public static class LogSettings
{
	public static void Start(LogConfig config)
	{
		LogLevel level = Enum.TryParse(config.Level, true, out LogLevel parsed) ? parsed : LogLevel.Info;
		LogFilter.Load(level, config.Disabled);
		LogFilter.Changed += Save;
		LogFile.Start();
	}

	private static void Save()
	{
		ConfigLoader.SaveLog(new LogConfig
		{
			Level = LogFilter.MinLevel.ToString().ToLowerInvariant(),
			Disabled = LogFilter.DisabledCategories(),
		});
	}
}
