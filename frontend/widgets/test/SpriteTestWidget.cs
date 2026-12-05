using Godot;

// A test widget for sprite sheets: plays one, a PNG cut into cells or a GIF.
public partial class SpriteTestWidget : OverlayWidget
{
	// What the widget is as big as while there is nothing to play.
	private static readonly Vector2 EmptySize = new(64, 64);

	private readonly SpriteSheetFrames _frames = new();
	private AnimatedSprite2D _sprite;
	// What the sprite was last built for.
	private string _shown;

	public const string TypeId = "test_sprite";
	protected override string Type => TypeId;

	public SpriteSheet Sprite { get; } = new("sprite");

	public override void _Ready()
	{
		Rebuild();
	}

	// Follows changes, such as a drop, a slider or an undo.
	public override void _Process(double delta)
	{
		if (_shown != BuildKey())
			Rebuild();

		if (_sprite is not null)
		{
			_sprite.SpeedScale = Sprite.IsGif ? Sprite.Speed : 1;
			_sprite.TextureFilter = Sprite.Pixelated
				? CanvasItem.TextureFilterEnum.Nearest
				: CanvasItem.TextureFilterEnum.ParentNode;
		}

		if (_sprite is not null && !Sprite.IsGif)
			_sprite.SpriteFrames.SetAnimationSpeed(GifSprite.Animation, Sprite.Fps);
	}

	public override WidgetProperty[] Properties(WidgetActions actions)
	{
		WidgetProperty[] sprite = SpriteSheetRows.Create("Sprite", Sprite,
			(property, value, scrolled) => actions.SetSetting(this, Sprite, property, value, scrolled));

		return [.. sprite, .. base.Properties(actions)];
	}

	public override void Load(ConfigFile file)
	{
		base.Load(file);
		Sprite.Load(file, Name);
	}

	public override void Save(ConfigFile file)
	{
		base.Save(file);
		Sprite.Save(file, Name);
	}

	protected override void ApplyFlip()
	{
		if (_sprite is not null)
			(_sprite.FlipH, _sprite.FlipV) = (FlipH, FlipV);
	}

	// What needs new frames: the file and the cutting. Speed is applied as it is.
	private string BuildKey()
	{
		return $"{Sprite.FileName}|{Sprite.CellWidth}|{Sprite.CellHeight}|{Sprite.Frames}";
	}

	private void Rebuild()
	{
		_shown = BuildKey();
		_sprite?.QueueFree();
		_sprite = null;

		SpriteFrames frames = _frames.Build(Sprite, out Vector2 size);
		if (frames is null || frames.GetFrameCount(GifSprite.Animation) == 0)
		{
			Size = EmptySize;
			return;
		}

		Size = size;
		_sprite = new AnimatedSprite2D { SpriteFrames = frames, Centered = false };
		Content.AddChild(_sprite);
		_sprite.Play(GifSprite.Animation);
		ApplyFlip();
	}
}
