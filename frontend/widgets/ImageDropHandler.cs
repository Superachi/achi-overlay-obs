using Godot;
using System.Collections.Generic;

// Turns PNG, JPG, GIF, ICO and SVG files dropped onto the window into image widgets.
// Only in edit mode. New widgets are added next to this node, under the same parent.
public partial class ImageDropHandler : Node
{
	private static readonly Logger _log = Log.For("Image");

	// How far apart several files dropped at once are placed.
	private const float Spacing = 30;

	private readonly EditMode _editMode;

	// Godot needs a constructor without parameters.
	public ImageDropHandler() { }

	public ImageDropHandler(EditMode editMode)
	{
		_editMode = editMode;
	}

	public override void _Ready()
	{
		GetWindow().FilesDropped += OnFilesDropped;
	}

	public override void _ExitTree()
	{
		// The window outlives this node, so unsubscribe.
		GetWindow().FilesDropped -= OnFilesDropped;
	}

	private void OnFilesDropped(string[] files)
	{
		Vector2 position = DropPoint.In(this);
		// What is dropped on a floating panel is for its settings.
		if (Modal.IsOpen || FloatingPanel.Covers(GetTree(), position)
			|| Toast.Covers(GetTree(), position))
			return;

		if (!_editMode.IsOn)
		{
			_log.Warning("Images can only be dropped in edit mode.");
			Notifications.Warning("Can't add the image", "Images can only be dropped in edit mode.");
			return;
		}

		var added = new List<OverlayWidget>();

		foreach (string source in files)
		{
			if (source.GetExtension().ToLowerInvariant() is "wav" or "mp3")
			{
				_log.Warning("Drop sounds on a sound button's Sound setting, in its Properties.");
				Notifications.Warning("Can't add the sound",
					"Drop sounds on a sound button's Sound setting, in its Properties.");
				continue;
			}

			// An empty widget that takes images gets it instead.
			if (_editMode.DropOnWidget(position, source))
				continue;

			OverlayWidget widget = AddImage(source, position);
			if (widget is null)
				continue;

			added.Add(widget);
			position += new Vector2(Spacing, Spacing);
		}

		if (added.Count > 0)
			_editMode.RecordDrop(added);
	}

	// Returns null if the file could not be added.
	private OverlayWidget AddImage(string source, Vector2 position)
	{
		// Loading it first means broken files are never copied.
		Node content = ImageContent.Create(source, out Vector2 size);
		if (content == null)
			return null;

		content.Free(); // The widget draws its own.

		string fileName = FileStore.CopyIn(source, ImageContent.Folder);
		if (fileName == null)
			return null;

		var widget = (StylizedRectangleWidget)LayoutLoader.New(StylizedRectangleWidget.ImagePresetId);
		widget.Position = position.Round();
		GetParent().AddChild(widget);
		widget.ShowPicture(fileName, size);
		LayoutLoader.SaveWidget(widget);
		return widget;
	}
}
