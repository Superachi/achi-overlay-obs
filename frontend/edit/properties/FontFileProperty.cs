using System;

// A font among a widget's properties: drop or browse for a TTF, OTF, WOFF or WOFF2, or
// pick an installed one.
// SetFile is given the name of the stored copy, or empty for none, and has to go
// through the edit history. Save the name under a key LayoutCleanup knows
// (such as "*_font"), or the copy is removed as unused. Draw it with Fonts.Get.
public record FontFileProperty(string Label, StoredFile Font, Action<string> SetFile)
	: FileProperty(Label, Fonts.Extensions, () => Font.FileName,
		source => CopyAndSet(source, SetFile),
		() => SetFile(""),
		"Drag a font here",
		PickInstalled: new LinkedWindow("System fonts", () => new SystemFontPicker(
			() => Font.FileName, source => CopyAndSet(source, SetFile))))
{
	private static readonly Logger _log = Log.For("Font");

	// A file that isn't a font is not copied, and the old font stays.
	private static void CopyAndSet(string source, Action<string> set)
	{
		if (Fonts.Load(source) is null)
		{
			// The file name only: the folder may have the user's name in it.
			string name = System.IO.Path.GetFileName(source);
			_log.Warning("\"{File}\" is not a readable TTF, OTF, WOFF or WOFF2 font.", name);
			Notifications.Warning("Can't read the font",
				$"\"{name}\" is not a readable TTF, OTF, WOFF or WOFF2 font. The old font stays.");
			return;
		}

		string fileName = FileStore.CopyIn(source, Fonts.Folder);
		if (fileName is not null)
			set(fileName);
	}
}
