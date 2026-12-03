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
			error = file.Save(Path);
		}

		if (error != Error.Ok)
		{
			GD.PushError($"Could not read or create {Path}: {error}");
			return config;
		}

		config.Twitch.Channel = file.GetValue("twitch", "channel", config.Twitch.Channel).AsString();
		return config;
	}
}
