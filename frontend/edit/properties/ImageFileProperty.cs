using System;
using Godot;

// An image among a widget's properties: drop or browse for a PNG, JPG, GIF, ICO or SVG.
// SetFile is given the name of the stored copy, or empty for none, and has to go
// through the edit history. Save the name under a key LayoutCleanup knows
// (such as "*_image"), or the copy is removed as unused.
public record ImageFileProperty(string Label, StoredFile Image, Action<string> SetFile)
	: FileProperty(Label, ImageContent.Extensions, () => Image.FileName,
		source => CopyAndSet(source, SetFile),
		() => SetFile(""),
		"Drag an image here")
{
	// A file that can't be drawn is not copied, and the old image stays.
	private static void CopyAndSet(string source, Action<string> set)
	{
		// Loading it first means broken files are never copied.
		CanvasItem content = ImageContent.Create(source, out _);
		if (content is null)
			return;

		content.Free();
		string fileName = FileStore.CopyIn(source, ImageWidget.Folder);
		if (fileName is not null)
			set(fileName);
	}
}
