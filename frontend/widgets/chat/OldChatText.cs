using Godot;

// Layout files from before the chat used the shared TextStyle named two of its keys
// differently. The size, bold, italic and outline keys are the same.
public static class OldChatText
{
	// Old ending, new ending.
	private static readonly (string Old, string New)[] Renamed = [
		("color", "colour"),
		("outline_size", "outline_thickness"),
	];

	// Call after style.Load. A key the style has saved itself wins over the old one.
	public static void Load(ConfigFile file, string section, string prefix, TextStyle style)
	{
		if (Has(file, section, prefix, 0))
			style.Colour = file.GetValue(section, $"{prefix}_color").AsColor();

		if (Has(file, section, prefix, 1))
			style.OutlineThickness = Mathf.RoundToInt(
				file.GetValue(section, $"{prefix}_outline_size").AsSingle());
	}

	// The old keys, once the style has saved its own.
	public static void Erase(ConfigFile file, string section, string prefix)
	{
		foreach ((string old, _) in Renamed)
		{
			if (file.HasSectionKey(section, $"{prefix}_{old}"))
				file.EraseSectionKey(section, $"{prefix}_{old}");
		}
	}

	// Whether only the old one of a pair is there.
	private static bool Has(ConfigFile file, string section, string prefix, int pair)
	{
		return file.HasSectionKey(section, $"{prefix}_{Renamed[pair].Old}")
			&& !file.HasSectionKey(section, $"{prefix}_{Renamed[pair].New}");
	}
}
