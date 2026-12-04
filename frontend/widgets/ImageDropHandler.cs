using Godot;
using System;
using System.Linq;

// Turns PNG and JPG files dropped onto the window into image widgets.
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
		Vector2 position = DropPosition();

		foreach (string source in files)
		{
			if (AddImage(source, position))
				position += new Vector2(Spacing, Spacing);
		}
	}

	// Temporary (GIF iteration 1): shows that decoding works inside Godot.
	private static void LogGif(string source)
	{
		GifAnimation gif = GifDecoder.Decode(source, out string error);

		if (gif == null)
			Log.Warning($"Could not decode \"{source}\": {error}.");
		else
			Log.Info($"GIF {gif.Width}x{gif.Height}, {gif.Frames.Length} frames, " +
				$"durations in ms: {string.Join(", ", gif.Frames.Select(frame => frame.DurationMs))}");
	}

	private bool AddImage(string source, Vector2 position)
	{
		string extension = source.GetExtension().ToLowerInvariant();
		if (extension == "gif")
		{
			LogGif(source);
			return false;
		}

		Image image = extension is "png" or "jpg" or "jpeg" ? Image.LoadFromFile(source) : null;

		if (image == null || image.IsEmpty())
		{
			Log.Warning($"Ignored \"{source}\": not a readable PNG or JPG.");
			return false;
		}

		string fileName = ImageStore.CopyIn(source);
		if (fileName == null)
			return false;

		// Shrink images that are larger than the canvas. Never enlarge.
		Vector2 canvas = GetViewport().GetVisibleRect().Size;
		float scale = Math.Min(1, Math.Min(canvas.X / image.GetWidth(), canvas.Y / image.GetHeight()));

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
