using Godot;

// Shows a PNG, JPG, GIF, ICO or SVG from user://images/.
public partial class ImageWidget : OverlayWidget
{
	public const string Folder = "user://images/";

	// The TextureRect or AnimatedSprite2D showing the file.
	private CanvasItem _content;
	private readonly ImageBlur _blurEffect = new();
	private float _blur;

	protected override string Type => "image";

	// File name inside the images folder, e.g. "kirby.png".
	public string File { get; set; } = "";

	// The most edit mode can set.
	public const float MaxBlur = 64;

	// In pixels of the file; 0 is sharp.
	public float Blur
	{
		get => _blur;
		set
		{
			_blur = Mathf.Clamp(value, 0, MaxBlur);
			ApplyBlur();
		}
	}

	public override void _Ready()
	{
		string path = Folder + File;
		CanvasItem content = null;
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
		ApplyBlur();
	}

	public override WidgetProperty[] Properties(WidgetActions actions)
	{
		return [.. base.Properties(actions), actions.BlurProperty(this)];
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
		Blur = file.GetValue(Name, "blur", Blur).AsSingle();
	}

	public override void Save(ConfigFile file)
	{
		base.Save(file);
		file.SetValue(Name, "file", File);
		file.SetValue(Name, "blur", Blur);
	}

	// Loading comes before _Ready, when there is nothing to blur yet.
	private void ApplyBlur()
	{
		if (_content is not null)
			_blurEffect.Apply(_content, _blur);
	}
}
