using Godot;

// A button that plays a sound: a speaker icon and a name.
public partial class SoundButtonWidget : OverlayWidget
{
	// Looks defined in theme.tres.
	private readonly PanelContainer _box = new() { ThemeTypeVariation = "SoundButtonPanel" };
	private readonly Label _text = new() { ThemeTypeVariation = "SoundButtonLabel" };
	// The name shown. Empty means the file's name.
	private string _label = "";
	// A plain file name in Sounds.Folder, or empty for none.
	private string _sound = "";
	private float _volume = 1;

	protected override string Type => "sound_button";

	// Mirrored text would be unreadable.
	public override bool CanFlipHorizontally => false;
	public override bool CanFlipVertically => false;

	public SoundButtonWidget()
	{
		// Outside edit mode the button takes clicks itself.
		MouseFilter = MouseFilterEnum.Stop;
		MouseDefaultCursorShape = CursorShape.PointingHand;
	}

	public override void _Ready()
	{
		var row = new HBoxContainer();
		row.AddThemeConstantOverride("separation", 10);
		row.AddChild(new TextureRect
		{
			Texture = Icons.Load("volume-high"),
			StretchMode = TextureRect.StretchModeEnum.KeepCentered
		});
		row.AddChild(_text);
		_box.AddChild(row);
		Content.AddChild(_box);

		_box.MinimumSizeChanged += FitBox;
		ShowName();
	}

	// A deleted button is only hidden, so it must not take clicks.
	public override bool _HasPoint(Vector2 point)
	{
		return !Deleted && new Rect2(Vector2.Zero, Size).HasPoint(point);
	}

	// Edit mode covers the widgets, so this only gets clicks while it is off.
	public override void _GuiInput(InputEvent @event)
	{
		if (@event is InputEventMouseButton { ButtonIndex: MouseButton.Left, Pressed: false } release
			&& new Rect2(Vector2.Zero, Size).HasPoint(release.Position))
		{
			Click();
			AcceptEvent();
		}
	}

	public override void Click()
	{
		if (_sound != "")
			Sounds.Play(_sound, _volume);
	}

	public override void Load(ConfigFile file)
	{
		base.Load(file);

		string section = Name;
		_label = file.GetValue(section, "name", _label).AsString();
		_sound = file.GetValue(section, "sound", _sound).AsString();
		_volume = file.GetValue(section, "volume", _volume).AsSingle();
	}

	public override void Save(ConfigFile file)
	{
		base.Save(file);

		string section = Name;
		file.SetValue(section, "name", _label);
		file.SetValue(section, "sound", _sound);
		file.SetValue(section, "volume", _volume);
	}

	private void ShowName()
	{
		if (_label != "")
			_text.Text = _label;
		else
			_text.Text = _sound == "" ? "No sound" : _sound.GetBaseName();

		FitBox();
	}

	// The widget is as big as its icon and name need.
	private void FitBox()
	{
		Size = _box.GetCombinedMinimumSize();
		_box.Size = Size;
	}
}
