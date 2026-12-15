using System;
using Godot;

// Fills an AppConfig from user://config.cfg, using Godot's ConfigFile.
public static class ConfigLoader
{
	private static readonly Logger _log = Log.For("Config");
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
			SetBackground(file, config.Background);
			file.SetValue("edit", "show_bounds", config.Edit.ShowBounds);
			file.SetValue("layer_list", "open", config.LayerList.Open);
			file.SetValue("notifications", "show_popups", config.Notifications.ShowPopups);
			file.SetValue("microphone", "device", config.Microphone.Device);
			error = file.Save(Path);
		}

		if (error != Error.Ok)
		{
			_log.Error("Could not read or create {Path}: {Error}", Path, error);
			return config;
		}

		config.Twitch.Channel = file.GetValue("twitch", "channel", config.Twitch.Channel).AsString();
		config.TopBar.Edge = file.GetValue("topbar", "edge", config.TopBar.Edge).AsString();
		LoadBackground(file, config.Background);
		config.Edit.ShowBounds =
			file.GetValue("edit", "show_bounds", config.Edit.ShowBounds).AsBool();
		config.LayerList.Open =
			file.GetValue("layer_list", "open", config.LayerList.Open).AsBool();
		if (file.HasSectionKey("layer_list", "position"))
			config.LayerList.Position = file.GetValue("layer_list", "position").AsVector2();
		if (file.HasSectionKey("layer_list", "size"))
			config.LayerList.Size = file.GetValue("layer_list", "size").AsVector2();
		config.Log.Level = file.GetValue("log", "level", config.Log.Level).AsString();
		config.Log.Disabled = file.GetValue("log", "disabled", config.Log.Disabled).AsStringArray();
		config.Notifications.ShowPopups = file.GetValue("notifications", "show_popups",
			config.Notifications.ShowPopups).AsBool();
		config.Microphone.Device =
			file.GetValue("microphone", "device", config.Microphone.Device).AsString();
		return config;
	}

	public static void SaveShowPopups(bool show)
	{
		Save(file => file.SetValue("notifications", "show_popups", show), "[notifications] show_popups");
	}

	public static void SaveMicrophone(string device)
	{
		Save(file => file.SetValue("microphone", "device", device), "[microphone] device");
	}

	public static void SaveLog(LogConfig log)
	{
		Save(file =>
		{
			file.SetValue("log", "level", log.Level);
			file.SetValue("log", "disabled", log.Disabled);
		}, "[log]");
	}

	public static void SaveChannel(string channel)
	{
		Save(file => file.SetValue("twitch", "channel", channel), "[twitch] channel");
	}

	public static void SaveTopBarEdge(string edge)
	{
		Save(file => file.SetValue("topbar", "edge", edge), "[topbar] edge");
	}

	public static void SaveLayerList(LayerListConfig list)
	{
		Save(file =>
		{
			file.SetValue("layer_list", "open", list.Open);
			if (list.Position is Vector2 position)
				file.SetValue("layer_list", "position", position);
			if (list.Size is Vector2 size)
				file.SetValue("layer_list", "size", size);
		}, "[layer_list]");
	}

	public static void SaveShowBounds(bool show)
	{
		Save(file => file.SetValue("edit", "show_bounds", show), "[edit] show_bounds");
	}

	public static void SaveBackground(BackgroundConfig background)
	{
		Save(file => SetBackground(file, background), "[background]");
	}

	// A value that is missing keeps its default.
	private static void LoadBackground(ConfigFile file, BackgroundConfig background)
	{
		Variant Get(string key, Variant fallback) => file.GetValue("background", key, fallback);

		background.Transparent = Get("transparent", background.Transparent).AsBool();
		background.ClearWhenUnfocused =
			Get("clear_when_unfocused", background.ClearWhenUnfocused).AsBool();
		background.FadeDelay = Get("fade_delay", background.FadeDelay).AsSingle();
		background.FadeOutTime =
			Get("fade_out_time", background.FadeOutTime).AsSingle();
		background.FadeInTime = Get("fade_in_time", background.FadeInTime).AsSingle();
		int pattern = Get("pattern", (int)background.Pattern).AsInt32();
		if (System.Enum.IsDefined((PatternStyle)pattern))
			background.Pattern = (PatternStyle)pattern;
		else
			_log.Warning("Unknown background pattern {Pattern}, using {Default}.",
				pattern, background.Pattern);
		background.GridSize = Get("grid_size", background.GridSize).AsInt32();
		background.GridTransparency =
			Get("grid_transparency", background.GridTransparency).AsSingle();
		background.GridColor1 = Get("grid_color_1", background.GridColor1).AsColor();
		background.GridColor2 = Get("grid_color_2", background.GridColor2).AsColor();
	}

	private static void SetBackground(ConfigFile file, BackgroundConfig background)
	{
		file.SetValue("background", "transparent", background.Transparent);
		file.SetValue("background", "clear_when_unfocused", background.ClearWhenUnfocused);
		file.SetValue("background", "fade_delay", background.FadeDelay);
		file.SetValue("background", "fade_out_time", background.FadeOutTime);
		file.SetValue("background", "fade_in_time", background.FadeInTime);
		file.SetValue("background", "pattern", (int)background.Pattern);
		file.SetValue("background", "grid_size", background.GridSize);
		file.SetValue("background", "grid_transparency", background.GridTransparency);
		file.SetValue("background", "grid_color_1", background.GridColor1);
		file.SetValue("background", "grid_color_2", background.GridColor2);
	}

	// Changes only what "change" sets, keeping the other values in the file.
	// "what" names that for the log.
	private static void Save(Action<ConfigFile> change, string what)
	{
		var file = new ConfigFile();
		Error error = file.Load(Path);

		if (error is Error.Ok or Error.FileNotFound)
		{
			change(file);
			error = file.Save(Path);
		}

		if (error != Error.Ok)
			_log.Error("Could not save {What} to {Path}: {Error}", what, Path, error);
	}
}
