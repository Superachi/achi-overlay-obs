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
			file.SetValue("overlay", "max_messages", config.Overlay.MaxMessages);
			error = file.Save(Path);
		}

		if (error != Error.Ok)
		{
			Log.Error($"Could not read or create {Path}: {error}");
			return config;
		}

		config.Twitch.Channel = file.GetValue("twitch", "channel", config.Twitch.Channel).AsString();
		config.Overlay.MaxMessages = file.GetValue("overlay", "max_messages", config.Overlay.MaxMessages).AsInt32();
		return config;
	}
}
