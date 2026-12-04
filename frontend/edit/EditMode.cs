using Godot;

// Whether the widgets are being arranged. Switched from the top bar.
public partial class EditMode : Node
{
	public bool IsOn { get; private set; }

	public void Set(bool on)
	{
		IsOn = on;
		Log.Info(on ? "edit mode on" : "edit mode off");
	}
}
