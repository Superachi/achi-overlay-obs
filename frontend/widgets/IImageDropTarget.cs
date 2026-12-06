// A widget that takes an image file dropped on it in edit mode, instead of the drop
// making a new image widget.
public interface IImageDropTarget
{
	// Takes the file if it wants it, setting it through the edit history. False leaves
	// the drop to the next file handler.
	bool TakeDroppedImage(string source, WidgetActions actions);
}
