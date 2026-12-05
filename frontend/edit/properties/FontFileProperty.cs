using System;

// A font among a widget's properties: drop or browse for a TTF or OTF. SetFile is given
// the name of the stored copy, or empty for the default font, and has to go through the
// edit history. Stored fonts are never cleaned up.
public record FontFileProperty(string Label, Func<string> Current, Action<string> SetFile)
	: FileProperty(Label, ["ttf", "otf"], Current,
		source => CopyAndSet(source, SetFile),
		() => SetFile(""),
		"Drag a font here")
{
	// A file that is not a font is not copied, and the old font stays.
	private static void CopyAndSet(string source, Action<string> set)
	{
		if (Fonts.Read(source) is null)
		{
			Log.Warning($"\"{source}\" is not a readable TTF or OTF.");
			return;
		}

		string fileName = FileStore.CopyIn(source, Fonts.Folder);
		if (fileName is not null)
			set(fileName);
	}
}
