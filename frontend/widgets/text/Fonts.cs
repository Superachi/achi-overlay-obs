using System.Collections.Generic;
using Godot;

// The game's own copies of font files, loaded once each.
public static class Fonts
{
	public const string Folder = "user://fonts/";

	private static readonly Dictionary<string, Font> Loaded = [];

	// The font in the folder with this file name, or null for none or an unreadable one:
	// the default font is then used.
	public static Font Load(string fileName)
	{
		if (fileName == "")
			return null;

		if (Loaded.TryGetValue(fileName, out Font cached))
			return cached;

		Font font = Read(Folder + fileName);
		if (font is null)
			Log.Warning($"Could not read the font \"{Folder + fileName}\".");

		Loaded[fileName] = font;
		return font;
	}

	// Null if the file is not a font. Also used to check a file before it is copied.
	public static Font Read(string path)
	{
		byte[] data = FileAccess.GetFileAsBytes(path);
		if (data is null || data.Length == 0)
			return null;

		var font = new FontFile { Data = data };
		return font.GetSupportedChars().Length == 0 ? null : font;
	}
}
