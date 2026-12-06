using Godot;

// Shows a PNG, JPG, GIF, ICO or SVG from user://images/.
public partial class ImageWidget : OverlayWidget
{
	private static readonly Logger _log = Log.For("Image");

	public const string Folder = "user://images/";

	// The TextureRect or AnimatedSprite2D showing the file.
	private CanvasItem _content;
	private readonly ImageBlur _blurEffect = new();
	private float _blur;
	private bool _pixelated;

	public const string TypeId = "image";
	protected override string Type => TypeId;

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
			ApplyLook();
		}
	}

	// Hard-edged pixels when scaled, instead of smoothed ones.
	public bool Pixelated
	{
		get => _pixelated;
		set
		{
			_pixelated = value;
			ApplyLook();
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
			_log.Warning("[{Widget}] could not load image \"{Path}\".", Name, path);
			QueueFree();
			return;
		}

		Content.AddChild(content);
		Size = size;
		_content = content;
		ApplyFlip();
		ApplyLook();
	}

	public override WidgetProperty[] Properties(WidgetActions actions)
	{
		var filtering = new ChoiceProperty("Filtering", ["Smooth", "Pixelated"], () => Pixelated ? 1 : 0,
			choice => actions.SetSetting(this, this, PropertyName.Pixelated, choice == 1), Reset: 0)
		{
			Tooltip = "How it looks when scaled. Pixelated keeps pixel art sharp, unless blurred.",
		};

		return [.. base.Properties(actions), filtering, actions.BlurProperty(this)];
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
		Pixelated = file.GetValue(Name, "pixelated", Pixelated).AsBool();
	}

	public override void Save(ConfigFile file)
	{
		base.Save(file);
		file.SetValue(Name, "file", File);
		file.SetValue(Name, "blur", Blur);
		file.SetValue(Name, "pixelated", Pixelated);
	}

	// Blur and filtering together, as both set the texture filter: a blur wins.
	// Loading comes before _Ready, when there is nothing to apply them to yet.
	private void ApplyLook()
	{
		if (_content is null)
			return;

		_blurEffect.Apply(_content, _blur);
		if (_pixelated && _blur == 0)
			_content.TextureFilter = TextureFilterEnum.Nearest;
	}
}
