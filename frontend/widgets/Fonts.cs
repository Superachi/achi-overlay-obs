using System.Collections.Generic;
using Godot;

// Loads the font files in user://fonts/, once each.
public static class Fonts
{
	public const string Folder = "user://fonts/";
	public static readonly string[] Extensions = ["ttf", "otf", "woff", "woff2"];

	// Null for a file that couldn't be read, so it is only warned about once.
	private static readonly Dictionary<string, Font> Cache = new();

	// Null if the path is not a readable font.
	public static Font Load(string path)
	{
		if (!FileAccess.FileExists(path))
			return null;

		var font = new FontFile();
		if (font.LoadDynamicFont(path) != Error.Ok || font.GetFaceCount() == 0)
			return null;

		return font;
	}

	// A stored font by file name. Null, for the default font, if there is none or it
	// can't be read.
	public static Font Get(string fileName)
	{
		if (fileName == "")
			return null;

		if (!Cache.TryGetValue(fileName, out Font font))
		{
			font = Load(Folder + fileName);
			if (font is null)
				Log.Warning($"Could not read the font \"{fileName}\". Using the default font.");
			Cache[fileName] = font;
		}

		return font;
	}
}
