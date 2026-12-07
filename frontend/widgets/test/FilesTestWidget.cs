using Godot;

// For trying out the image and font settings: a picture, fitted in a box, and a
// sample line in the chosen font.
public partial class FilesTestWidget : OverlayWidget
{
	private const string SampleText = "The quick brown fox jumps over the lazy dog";
	private static readonly Vector2 PictureArea = new(400, 240);

	// Both are saved under keys that LayoutCleanup knows by their endings.
	public StoredFile ImageSetting { get; } = new();
	public StoredFile FontSetting { get; } = new();

	private readonly Control _picture = new()
	{
		CustomMinimumSize = PictureArea,
		ClipContents = true,
	};
	private readonly Label _sample = new()
	{
		Text = SampleText,
		AutowrapMode = TextServer.AutowrapMode.WordSmart,
		VerticalAlignment = VerticalAlignment.Center,
		CustomMinimumSize = new Vector2(PictureArea.X, 60),
	};
	// What was last drawn, to notice changes by undo and redo.
	private string _shownImage;
	private string _shownFont;

	public const string TypeId = "test_files";
	protected override string Type => TypeId;

	public override void _Ready()
	{
		var rows = new VBoxContainer();
		Content.AddChild(rows);
		rows.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
		rows.AddChild(_picture);
		rows.AddChild(_sample);
		Size = PictureArea + new Vector2(0, 60);

		ShowImage();
		ShowFont();
	}

	public override void _Process(double delta)
	{
		if (_shownImage != ImageSetting.FileName)
			ShowImage();
		if (_shownFont != FontSetting.FileName)
			ShowFont();
	}

	public override WidgetProperty[] Properties(WidgetActions actions)
	{
		return [
			new ImageFileProperty("Image", ImageSetting,
				file => actions.SetSetting(this, ImageSetting, StoredFile.PropertyName.FileName, file))
			{
				Tooltip = "A PNG, JPG, GIF, ICO or SVG. Drop it here or browse for it.",
			},
			new FontFileProperty("Font", FontSetting,
				file => actions.SetSetting(this, FontSetting, StoredFile.PropertyName.FileName, file))
			{
				Tooltip = "A TTF, OTF, WOFF or WOFF2 font for the sample line. Drop it here or browse for it.",
			},
			.. base.Properties(actions),
		];
	}

	public override void Load(ConfigFile file)
	{
		base.Load(file);
		ImageSetting.FileName = file.GetValue(Name, "test_image", ImageSetting.FileName).AsString();
		FontSetting.FileName = file.GetValue(Name, "test_font", FontSetting.FileName).AsString();
		if (IsNodeReady())
		{
			ShowImage();
			ShowFont();
		}
	}

	public override void Save(ConfigFile file)
	{
		base.Save(file);
		file.SetValue(Name, "test_image", ImageSetting.FileName);
		file.SetValue(Name, "test_font", FontSetting.FileName);
	}

	private void ShowImage()
	{
		_shownImage = ImageSetting.FileName;
		foreach (Node old in _picture.GetChildren())
			old.QueueFree();

		string path = ImageContent.Folder + _shownImage;
		if (_shownImage == "" || !FileAccess.FileExists(path))
			return;

		CanvasItem content = ImageContent.Create(path, out Vector2 size);
		if (content is null)
			return;

		_picture.AddChild(content);
		Fit(content, size);
	}

	// Shrinks or enlarges the picture to fit the area, keeping its shape.
	private static void Fit(CanvasItem content, Vector2 size)
	{
		float scale = Mathf.Min(PictureArea.X / size.X, PictureArea.Y / size.Y);
		Vector2 shown = size * scale;
		Vector2 position = (PictureArea - shown) / 2;

		if (content is Control still)
		{
			still.Size = shown;
			still.Position = position;
		}
		else if (content is Node2D animated)
		{
			animated.Scale = Vector2.One * scale;
			animated.Position = position;
		}
	}

	private void ShowFont()
	{
		_shownFont = FontSetting.FileName;
		Font font = Fonts.Get(_shownFont);
		if (font is null)
		{
			_sample.RemoveThemeFontOverride("font");
			return;
		}

		_sample.AddThemeFontOverride("font", font);
		_sample.AddThemeFontSizeOverride("font_size", 32);
	}
}
