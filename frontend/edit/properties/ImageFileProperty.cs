using System;
using Godot;

// An image among a widget's properties: drop or browse for a PNG, JPG, GIF, ICO or SVG
// (set Extensions and Prompt to take fewer). Get gives the stored file's name, empty for
// none. SetFile is given the name of the stored copy, or empty for none, and has to go
// through the edit history. Save the name under a key LayoutCleanup knows
// (such as "*_image"), or the copy is removed as unused.
public record ImageFileProperty(string Label, Func<string> Get, Action<string> SetFile)
	: FileProperty(Label, ImageContent.Extensions, Get,
		source => CopyAndSet(source, SetFile),
		() => SetFile(""),
		"Drag an image here")
{
	public ImageFileProperty(string label, StoredFile image, Action<string> setFile)
		: this(label, () => image.FileName, setFile) { }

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
