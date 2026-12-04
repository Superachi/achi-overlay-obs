using Godot;
using System.Collections.Generic;

// Creates the widgets listed in user://layout.cfg, one per section.
public static class LayoutLoader
{
	private const string Path = "user://layout.cfg";

	// New kinds of widget are added here.
	private static OverlayWidget Create(string type)
	{
		return type switch
		{
			"chat" => new ChatWidget(),
			"image" => new ImageWidget(),
			"log" => new LogWidget(),
			_ => null
		};
	}

	// Used on first run: writes a layout with only the chat.
	private static List<OverlayWidget> CreateDefault()
	{
		var chat = new ChatWidget { Name = "chat" };
		var file = new ConfigFile();
		chat.Save(file);

		Error error = file.Save(Path);
		if (error != Error.Ok)
			Log.Error($"Could not create {Path}: {error}");

		return new List<OverlayWidget> { chat };
	}

	// The widgets still need to be added to the scene tree.
	public static List<OverlayWidget> Load()
	{
		var file = new ConfigFile();
		Error error = file.Load(Path);

		if (error == Error.FileNotFound)
			return CreateDefault();

		if (error != Error.Ok)
		{
			// The file is left alone, so a typo doesn't lose the layout.
			Log.Error($"Could not read {Path}: {error}. Using the default layout.");
			return new List<OverlayWidget> { new ChatWidget { Name = "chat" } };
		}

		var widgets = new List<OverlayWidget>();
		foreach (string section in file.GetSections())
		{
			// A hand-written section may lack "type": [chat] is then a chat.
			string type = file.GetValue(section, "type", section).AsString();
			OverlayWidget widget = Create(type);

			if (widget == null)
			{
				Log.Warning($"Skipped [{section}] in {Path}: unknown type \"{type}\".");
				continue;
			}

			widget.Name = section;
			widget.Load(file);
			widgets.Add(widget);
		}

		return widgets;
	}

	// The first free id such as "image_1", counting skipped sections as taken.
	public static string NextId(string prefix)
	{
		var file = new ConfigFile();
		file.Load(Path);

		int number = 1;
		while (file.HasSection($"{prefix}_{number}"))
			number++;

		return $"{prefix}_{number}";
	}

	// Adds or updates one widget's section, keeping the others.
	public static void SaveWidget(OverlayWidget widget)
	{
		var file = new ConfigFile();
		Error error = file.Load(Path);

		// Don't overwrite a file we couldn't read.
		if (error == Error.Ok || error == Error.FileNotFound)
		{
			widget.Save(file);
			error = file.Save(Path);
		}

		if (error != Error.Ok)
			Log.Error($"Could not save [{widget.Name}] to {Path}: {error}");
	}
}
