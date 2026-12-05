using Godot;

// A button that plays a sound: a speaker icon and a name. It looks and animates as
// the top bar's buttons, being the same ActionButton.
public partial class SoundButtonWidget : OverlayWidget
{
	private readonly ActionButton _button;
	private string _title = "";
	// The file the label was last written for.
	private string _shownSound;
	protected override string Type => "sound_button";

	// Mirrored text would be unreadable.
	public override bool CanFlipHorizontally => false;
	public override bool CanFlipVertically => false;

	// The name shown. Empty means the file's name.
	public string Title
	{
		get => _title;
		set { _title = value; ShowName(); }
	}

	// Its volume keeps the key it had before there were other settings.
	public SoundSettings Audio { get; } = new("sound", "volume");

	public SoundButtonWidget()
	{
		_button = new ActionButton(new MenuEntry("", PlaySound, Icon: Icons.Load("volume-high")));
	}

	// Unlike other widgets, it takes the mouse itself outside edit mode.
	protected override bool TakesMouse => true;

	public override void _Ready()
	{
		Content.AddChild(_button);
		_button.MinimumSizeChanged += FitButton;
		ShowName();
		FitButton();
	}

	// Undo and redo change the sound without telling us.
	public override void _Process(double delta)
	{
		if (_shownSound != Audio.FileName)
			ShowName();
	}

	// Its own settings first, then those every widget has.
	public override WidgetProperty[] Properties(WidgetActions actions)
	{
		return [
			new TextProperty("Name", () => Title,
				text => actions.SetSetting(this, this, PropertyName.Title, text.Trim())),
			new SoundProperty("Sound", Audio, file =>
				actions.SetSetting(this, Audio, SoundSettings.PropertyName.FileName, file)),
			new NumberProperty("Volume", 0, 1, 0.01, () => Audio.Volume,
				(value, scrolled) => actions.SetSetting(this, Audio, SoundSettings.PropertyName.Volume,
					(float)value, scrolled),
				Reset: 1, Preview: value => Audio.Volume = (float)value),
			.. base.Properties(actions),
		];
	}

	public override void Load(ConfigFile file)
	{
		base.Load(file);

		string section = Name;
		Title = file.GetValue(section, "name", Title).AsString();
		Audio.Load(file, section);
		ShowName();
	}

	public override void Save(ConfigFile file)
	{
		base.Save(file);

		string section = Name;
		file.SetValue(section, "name", Title);
		Audio.Save(file, section);
	}

	private void PlaySound()
	{
		Sounds.Play(Audio);
	}

	private void ShowName()
	{
		_shownSound = Audio.FileName;
		if (Title != "")
			_button.Text = Title;
		else
			_button.Text = _shownSound == "" ? "No sound" : _shownSound.GetBaseName();
	}

	// The widget is as big as its button needs.
	private void FitButton()
	{
		Size = _button.GetCombinedMinimumSize();
		_button.Size = Size;
	}
}
