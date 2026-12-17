using System.Linq;
using Godot;

// Dropping an image on a PNGTuber widget in edit mode.
public partial class PngTuberWidget
{
	// Fills the first empty slot, Idle first. With both filled, Idle is replaced. The eyes are
	// set in the settings only. A file that isn't an image is left to the next handler, which
	// makes a new widget for it.
	public bool TakeDroppedImage(string source, WidgetActions actions)
	{
		string extension = source.GetExtension().ToLowerInvariant();
		if (!ImageContent.Extensions.Contains(extension))
			return false;

		string fileName = ImageFileProperty.Copy(source);
		if (fileName is null)
			return false;

		TextureStyle slot = Idle.FileName == "" ? Idle : Speaking.FileName == "" ? Speaking : Idle;
		TextureRows.SetFile(this, actions, slot, fileName, BoxFor(fileName));
		return true;
	}

	// Asked before a picture is set: the first one sets the box to its size, as the Image widget
	// does. Later ones keep the box.
	public Vector2? BoxFor(string fileName)
	{
		if (Idle.FileName != "" || Speaking.FileName != "")
			return null;

		Vector2 size = ImageContent.SizeOf(ImageContent.Folder + fileName);
		return size == Vector2.Zero ? null : FittingSize(Idle.Turned(size));
	}
}
