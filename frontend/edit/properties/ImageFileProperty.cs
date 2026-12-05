using System;
using Godot;

// An image among a widget's properties: drop or browse for a PNG or GIF. SetFile is
// given the name of the stored copy, or empty for none, and has to go through the
// edit history. Cleanup only keeps the keys it knows: see LayoutCleanup.
public record ImageFileProperty(string Label, Func<string> Get, Action<string> SetFile)
	: FileProperty(Label, ["png", "gif"], Get,
		source => CopyAndSet(source, SetFile),
		() => SetFile(""),
		"Drag a PNG or GIF here")
{
	// A file that can't be shown is not copied, and the old image stays.
	private static void CopyAndSet(string source, Action<string> set)
	{
		// Creating it logs why a file is no good.
		Node content = ImageContent.Create(source, out _);
		if (content is null)
			return;

		content.Free();

		string fileName = FileStore.CopyIn(source, ImageWidget.Folder);
		if (fileName is not null)
			set(fileName);
	}
}
