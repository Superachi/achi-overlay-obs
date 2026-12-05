using Godot;

// A button that plays a sound: a speaker icon and a name. It looks and animates as
// the top bar's buttons, being the same ActionButton.
public partial class SoundButtonWidget : OverlayWidget
{
	private readonly ActionButton _button;
	private string _title = "";
	// The file the label was last written for.
	private string _shownSound;

	public const string TypeId = "sound_button";
	protected override string Type => TypeId;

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

	public override ConfigTab[] ConfigTabs(WidgetActions actions)
	{
		WidgetProperty[] sound = SoundRows.Create(Audio, (property, value, scrolled) =>
			actions.SetSetting(this, Audio, property, value, scrolled));

		return [
			new ConfigTab("Audio", [new ConfigGroup(null, sound)], "The sound and how it plays"),
			new ConfigTab("Widget", [new ConfigGroup(null, Properties(actions))],
				"The button itself"),
		];
	}

	// The Widget tab: its name, then the settings every widget has.
	public override WidgetProperty[] Properties(WidgetActions actions)
	{
		return [
			new TextProperty("Name", () => Title,
				text => actions.SetSetting(this, this, PropertyName.Title, text.Trim()))
			{
				Tooltip = "The text on the button. Leave empty to show the sound's file name.",
			},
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
