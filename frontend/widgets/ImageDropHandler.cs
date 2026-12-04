using Godot;
using System;

// Turns PNG, JPG and GIF files dropped onto the window into image widgets.
// New widgets are added next to this node, under the same parent.
public partial class ImageDropHandler : Node
{
	// How far apart several files dropped at once are placed.
	private const float Spacing = 30;

	public override void _Ready()
	{
		GetWindow().FilesDropped += OnFilesDropped;
	}

	public override void _ExitTree()
	{
		// The window outlives this node, so unsubscribe.
		GetWindow().FilesDropped -= OnFilesDropped;
	}

	// The mouse in canvas coordinates. The screen position is asked for directly,
	// because the game gets no mouse movement while a file is dragged over it.
	private Vector2 DropPosition()
	{
		Vector2 inWindow = DisplayServer.MouseGetPosition() - GetWindow().Position;
		return GetViewport().GetFinalTransform().AffineInverse() * inWindow;
	}

	private void OnFilesDropped(string[] files)
	{
		if (Modal.IsOpen)
			return;

		Vector2 position = DropPosition();

		foreach (string source in files)
		{
			if (AddImage(source, position))
				position += new Vector2(Spacing, Spacing);
		}
	}

	private bool AddImage(string source, Vector2 position)
	{
		// Loading it first means broken files are never copied.
		Node content = ImageContent.Create(source, out Vector2 size);
		if (content == null)
			return false;

		content.Free(); // The widget creates its own.

		string fileName = ImageStore.CopyIn(source);
		if (fileName == null)
			return false;

		// Shrink images that are larger than the canvas. Never enlarge.
		Vector2 canvas = GetViewport().GetVisibleRect().Size;
		float scale = Math.Min(1, Math.Min(canvas.X / size.X, canvas.Y / size.Y));

		var widget = new ImageWidget
		{
			Name = LayoutLoader.NextId("image"),
			File = fileName,
			Position = position.Round(),
			Scale = new Vector2(scale, scale)
		};

		LayoutLoader.SaveWidget(widget);
		GetParent().AddChild(widget);
		return true;
	}
}
