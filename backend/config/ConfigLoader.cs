using Godot;

// Fills an AppConfig from user://config.cfg, using Godot's ConfigFile.
public static class ConfigLoader
{
	private const string Path = "user://config.cfg";

	// Creates the file with default values if it doesn't exist.
	public static AppConfig Load()
	{
		var config = new AppConfig();
		var file = new ConfigFile();
		Error error = file.Load(Path);

		if (error == Error.FileNotFound)
		{
			file.SetValue("twitch", "channel", config.Twitch.Channel);
			file.SetValue("topbar", "edge", config.TopBar.Edge);
			error = file.Save(Path);
		}

		if (error != Error.Ok)
		{
			Log.Error($"Could not read or create {Path}: {error}");
			return config;
		}

		config.Twitch.Channel = file.GetValue("twitch", "channel", config.Twitch.Channel).AsString();
		config.TopBar.Edge = file.GetValue("topbar", "edge", config.TopBar.Edge).AsString();
		return config;
	}

	// Changes only the channel, keeping the other values in the file.
	public static void SaveChannel(string channel)
	{
		var file = new ConfigFile();
		Error error = file.Load(Path);

		if (error is Error.Ok or Error.FileNotFound)
		{
			file.SetValue("twitch", "channel", channel);
			error = file.Save(Path);
		}

		if (error != Error.Ok)
			Log.Error($"Could not save the channel to {Path}: {error}");
	}
}
