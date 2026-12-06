using Godot;
using System;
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
		if (Modal.IsOpen || FloatingPanel.Covers(GetTree(), position))
			return;

		if (!_editMode.IsOn)
		{
			_log.Warning("Images can only be dropped in edit mode.");
			return;
		}

		var added = new List<OverlayWidget>();

		foreach (string source in files)
		{
			if (source.GetExtension().ToLowerInvariant() is "wav" or "mp3")
			{
				_log.Warning("Drop sounds on a sound button's Sound setting, in its Properties.");
				continue;
			}

			// An empty widget that takes images, such as an image frame, gets it instead.
			if (_editMode.DropOnWidget(position, source))
				continue;

			ImageWidget widget = AddImage(source, position);
			if (widget is null)
				continue;

			added.Add(widget);
			position += new Vector2(Spacing, Spacing);
		}

		if (added.Count > 0)
			_editMode.RecordDrop(added);
	}

	// Returns null if the file could not be added.
	private ImageWidget AddImage(string source, Vector2 position)
	{
		// Loading it first means broken files are never copied.
		Node content = ImageContent.Create(source, out Vector2 size);
		if (content == null)
			return null;

		content.Free(); // The widget creates its own.

		string fileName = FileStore.CopyIn(source, ImageWidget.Folder);
		if (fileName == null)
			return null;

		// Shrink images that are larger than the canvas. Never enlarge.
		Vector2 canvas = GetViewport().GetVisibleRect().Size;
		float scale = Math.Min(1, Math.Min(canvas.X / size.X, canvas.Y / size.Y));

		var widget = new ImageWidget
		{
			Name = LayoutLoader.NextId(ImageWidget.TypeId),
			File = fileName,
			Position = position.Round(),
			Scale = new Vector2(scale, scale)
		};

		LayoutLoader.SaveWidget(widget);
		GetParent().AddChild(widget);
		return widget;
	}
}
