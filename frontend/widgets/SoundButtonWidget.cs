using Godot;

// A button that plays a sound: a speaker icon and a name. It looks and animates as
// the top bar's buttons, being the same ActionButton.
public partial class SoundButtonWidget : OverlayWidget
{
	private readonly ActionButton _button;
	private string _title = "";
	private string _soundFile = "";
	private float _volume = 1;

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

	// A plain file name in Sounds.Folder, or empty for none.
	public string SoundFile
	{
		get => _soundFile;
		set { _soundFile = value; ShowName(); }
	}

	// Linear, 0 to 1.
	public float Volume
	{
		get => _volume;
		set => _volume = Mathf.Clamp(value, 0, 1);
	}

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

	// Edit mode covers the button, so a click there is passed on to it.
	public override void Click()
	{
		_button.Press();
	}

	// Its own settings first, then those every widget has.
	public override WidgetProperty[] Properties(WidgetActions actions)
	{
		return [
			new TextProperty("Name", () => Title,
				text => actions.SetSetting(this, this, PropertyName.Title, text.Trim())),
			new FileProperty("Sound", ["wav", "mp3"], () => SoundFile,
				source => ImportSound(source, actions),
				() => actions.SetSetting(this, this, PropertyName.SoundFile, ""),
				PlaySound),
			new NumberProperty("Volume", 0, 1, 0.01, () => Volume,
				(value, scrolled) => actions.SetSetting(this, this, PropertyName.Volume,
					(float)value, scrolled),
				Reset: 1, Preview: value => Volume = (float)value),
			.. base.Properties(actions),
		];
	}

	public override void Load(ConfigFile file)
	{
		base.Load(file);

		string section = Name;
		Title = file.GetValue(section, "name", Title).AsString();
		SoundFile = file.GetValue(section, "sound", SoundFile).AsString();
		Volume = file.GetValue(section, "volume", Volume).AsSingle();
	}

	public override void Save(ConfigFile file)
	{
		base.Save(file);

		string section = Name;
		file.SetValue(section, "name", Title);
		file.SetValue(section, "sound", SoundFile);
		file.SetValue(section, "volume", Volume);
	}

	// A file that can't be played is not copied, and the old sound stays.
	private void ImportSound(string source, WidgetActions actions)
	{
		if (Sounds.Load(source) is null)
		{
			Log.Warning($"\"{source}\" is not a readable WAV or MP3.");
			return;
		}

		string fileName = FileStore.CopyIn(source, Sounds.Folder);
		if (fileName is not null)
			actions.SetSetting(this, this, PropertyName.SoundFile, fileName);
	}

	private void PlaySound()
	{
		if (SoundFile != "")
			Sounds.Play(SoundFile, Volume);
	}

	private void ShowName()
	{
		if (Title != "")
			_button.Text = Title;
		else
			_button.Text = SoundFile == "" ? "No sound" : SoundFile.GetBaseName();
	}

	// The widget is as big as its button needs.
	private void FitButton()
	{
		Size = _button.GetCombinedMinimumSize();
		_button.Size = Size;
	}
}
