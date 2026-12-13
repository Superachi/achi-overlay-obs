using Godot;

// Pauses edit mode while the background is cleared, as we are away from the
// overlay. Its menus, selection and file pickers stay as they were for when we are
// back. See issue #86.
public partial class EditPause : Node
{
	private readonly EditMode _editMode;
	private readonly ToggleButton _edit;
	// The buttons that are only there in edit mode.
	private readonly ActionButton[] _editButtons;
	// The focus is back, and we wait for the mouse button to be let go.
	private bool _resume;

	// Godot needs a constructor without parameters.
	public EditPause() { }

	public EditPause(EditMode editMode, ToggleButton edit, params ActionButton[] editButtons)
	{
		_editMode = editMode;
		_edit = edit;
		_editButtons = editButtons;
	}

	public void OnClearingChanged(bool clearing)
	{
		_resume = !clearing;
		if (clearing && _editMode.IsOn && !_editMode.IsPaused)
			Set(true);
	}

	// Not during a click: the Edit mode button may be what brought us back, and
	// showing it as on before its release would switch it off again.
	public override void _Process(double delta)
	{
		if (_resume && _editMode.IsPaused && !Input.IsMouseButtonPressed(MouseButton.Left))
			Set(false);
	}

	public void Set(bool paused)
	{
		_editMode.SetPaused(paused);
		_edit.ShowState(!paused);
		foreach (ActionButton button in _editButtons)
			button.SetShown(!paused);
	}
}
