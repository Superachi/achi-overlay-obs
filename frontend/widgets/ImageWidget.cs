using Godot;

// Shows a PNG, JPG or GIF from user://images/.
public partial class ImageWidget : OverlayWidget
{
	// The TextureRect or AnimatedSprite2D showing the file.
	private Node _content;

	protected override string Type => "image";

	// File name inside the images folder, e.g. "kirby.png".
	public string File { get; set; } = "";

	public override void _Ready()
	{
		string path = ImageStore.Folder + File;
		Node content = null;
		Vector2 size = Vector2.Zero;
		if (FileAccess.FileExists(path))
			content = ImageContent.Create(path, out size);

		if (content == null)
		{
			// Only the node goes away. The section stays in the layout file.
			Log.Warning($"[{Name}] could not load image \"{path}\".");
			QueueFree();
			return;
		}

		Content.AddChild(content);
		Size = size;
		_content = content;
		ApplyFlip();
	}

	// Mirrors the picture where it is.
	protected override void ApplyFlip()
	{
		if (_content is TextureRect still)
			(still.FlipH, still.FlipV) = (FlipH, FlipV);
		else if (_content is AnimatedSprite2D animated)
			(animated.FlipH, animated.FlipV) = (FlipH, FlipV);
	}

	public override void Load(ConfigFile file)
	{
		base.Load(file);
		File = file.GetValue(Name, "file", File).AsString();
	}

	public override void Save(ConfigFile file)
	{
		base.Save(file);
		file.SetValue(Name, "file", File);
	}
}
