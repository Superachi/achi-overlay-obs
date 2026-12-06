// The [log] section of the config file.
public class LogConfig
{
	// The lowest level that shows: "debug" or "info".
	public string Level { get; set; } = "info";

	// Categories that are switched off. New categories are on, so this lists what is off.
	public string[] Disabled { get; set; } = [];
}
