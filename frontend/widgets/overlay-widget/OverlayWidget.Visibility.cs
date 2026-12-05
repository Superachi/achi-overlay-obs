using Godot;

// Whether a widget is on the overlay: soft deleted, or hidden from the widget list.
// Not Godot's ProcessMode.Disabled, which neither hides a node nor stops its signals,
// so a disabled chat would still make sound.
public abstract partial class OverlayWidget
{
	private bool _deleted;
	private bool _hidden;
	// Fades and grows or shrinks what is drawn. We animate Content, never the widget
	// itself, whose scale and position are saved.
	private readonly Transition _appearance;

	// Soft delete: hidden and marked in the layout file, so it can still come back.
	public bool Deleted
	{
		get => _deleted;
		set
		{
			bool wasDrawn = IsDrawn;
			_deleted = value;
			ShowIfDrawn(wasDrawn);
		}
	}

	// Switched off with its eye in the widget list: not drawn, silent and not clickable,
	// but still there. Not called Hidden, which is a signal of Godot's.
	public bool IsHidden
	{
		get => _hidden;
		set
		{
			bool wasDrawn = IsDrawn;
			_hidden = value;
			ShowIfDrawn(wasDrawn);
		}
	}

	// Whether it is on screen. While false it also has to be silent.
	public bool IsDrawn => !_deleted && !_hidden;

	// Grows in, for a widget that was just added.
	public void Appear()
	{
		_appearance.Snap(false);
		_appearance.Show();
	}

	// Animates, except while the widget is still being loaded.
	private void ShowIfDrawn(bool wasDrawn)
	{
		if (IsDrawn == wasDrawn)
			return;

		if (!IsNodeReady())
			_appearance.Snap(IsDrawn);
		else if (IsDrawn)
			_appearance.Show();
		else
			_appearance.Hide();
	}
}
