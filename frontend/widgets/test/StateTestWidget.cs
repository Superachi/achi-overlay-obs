using Godot;

// A click counter, to try out widget state: the count is kept in the state file,
// so it survives a restart but is not a setting.
public partial class StateTestWidget : OverlayWidget
{
	private readonly ActionButton _button;
	private int _count;

	public const string TypeId = "test_state";
	protected override string Type => TypeId;

	// Clicked outside edit mode, as the sound button is.
	protected override bool TakesMouse => true;

	// Mirrored text would be unreadable.
	public override bool CanFlipHorizontally => false;
	public override bool CanFlipVertically => false;

	public StateTestWidget()
	{
		_button = new ActionButton(new MenuEntry("", CountClick, Icon: Icons.Load("plus")));
	}

	public override void _Ready()
	{
		Content.AddChild(_button);
		_button.MinimumSizeChanged += FitButton;
		ShowCount();
		FitButton();
	}

	public override void LoadState(ConfigFile file)
	{
		_count = file.GetValue(Name, "count", _count).AsInt32();
		ShowCount();
	}

	public override void SaveState(ConfigFile file)
	{
		file.SetValue(Name, "count", _count);
	}

	private void CountClick()
	{
		_count++;
		ShowCount();
		SaveToState();
	}

	private void ShowCount()
	{
		_button.Text = _count.ToString();
	}

	// The widget is as big as its button needs.
	private void FitButton()
	{
		Size = _button.GetCombinedMinimumSize();
		_button.Size = Size;
	}
}
