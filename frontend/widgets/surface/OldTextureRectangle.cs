using System.Linq;
using Godot;

// Layout files from before the stylized rectangle (issue #43) may hold a "texture_rectangle",
// which the stylized rectangle replaced. Its keys are moved to where a stylized rectangle
// keeps them, in the file as read: the next save writes the new ones only.
public static class OldTextureRectangle
{
	public const string TypeId = "texture_rectangle";

	// The old SurfaceStyle keys that were the tint and gradient mask, not the box's colour.
	private static readonly string[] TintKeys = [
		"color", "transparency", "gradient", "end_color", "end_transparency", "direction",
	];

	private static readonly Logger _log = Log.For("Layout");

	// Makes the section a stylized rectangle in texture mode.
	public static void Convert(ConfigFile file, string section)
	{
		foreach (string key in TintKeys)
			Move(file, section, $"surface_{key}", $"surface_tint_{key}");

		foreach (string key in file.GetSectionKeys(section).ToArray())
		{
			if (key.StartsWith("texture_") || key.StartsWith("mask_"))
				Move(file, section, key, $"surface_{key}");
		}

		file.SetValue(section, "surface_fill", RectangleStyle.TextureFill);
		file.SetValue(section, "type", StylizedRectangleWidget.TypeId);
		_log.Info("Converted [{Section}] from a textured to a stylized rectangle.", section);
	}

	private static void Move(ConfigFile file, string section, string from, string to)
	{
		if (!file.HasSectionKey(section, from))
			return;

		file.SetValue(section, to, file.GetValue(section, from));
		file.EraseSectionKey(section, from);
	}
}
