using Godot;
using System.Collections.Generic;

// Creates the widgets listed in user://layout.cfg, one per section.
public static class LayoutLoader
{
	private const string Path = "user://layout.cfg";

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

	// New kinds of widget are added here.
	private static OverlayWidget Create(string type)
	{
		return type switch
		{
			"chat" => new ChatWidget(),
			"image" => new ImageWidget(),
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
}
