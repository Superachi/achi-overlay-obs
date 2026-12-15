using System.Collections.Generic;
using Godot;

// Loads the font files in user://fonts/, once each.
public static class Fonts
{
	private static readonly Logger _log = Log.For("Font");

	public const string Folder = "user://fonts/";
	public static readonly string[] Extensions = ["ttf", "otf", "woff", "woff2"];

	// Only fonts that could be read, so a failed one is tried again.
	private static readonly Dictionary<string, Font> Cache = new();
	// So a failed one is only warned about once.
	private static readonly HashSet<string> Warned = new();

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
		// A name with folders in it, as from an edited layout file, could lead outside.
		if (fileName == "" || fileName != fileName.GetFile())
			return null;

		if (!Cache.TryGetValue(fileName, out Font font))
		{
			font = Load(Folder + fileName);
			if (font is not null)
				Cache[fileName] = font;
			else if (Warned.Add(fileName))
			{
				_log.Warning("Could not read the font \"{File}\". Using the default font.", fileName);
				Notifications.Warning("Can't read the font",
					$"\"{fileName}\" could not be read. The default font is used.");
			}
		}

		return font;
	}
}
