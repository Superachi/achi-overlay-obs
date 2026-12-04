using Godot;

// Shows a PNG or JPG from user://images/.
public partial class ImageWidget : OverlayWidget
{
	private const string Folder = "user://images/";

	protected override string Type => "image";

	// File name inside the images folder, e.g. "kirby.png".
	public string File { get; set; } = "";

	public override void _Ready()
	{
		string path = Folder + File;
		Image image = FileAccess.FileExists(path) ? Image.LoadFromFile(path) : null;

		if (image == null || image.IsEmpty())
		{
			// Only the node goes away. The section stays in the layout file.
			Log.Warning($"[{Name}] could not load image \"{path}\".");
			QueueFree();
			return;
		}

		var picture = new TextureRect { Texture = ImageTexture.CreateFromImage(image) };
		AddChild(picture);
		Size = image.GetSize();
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
