using Godot;

// Makes the outline of the text box being typed in pulse, as ToggleButtons do. Add
// one to the scene; it looks after every LineEdit and TextEdit of its viewport.
public partial class FocusGlow : Node
{
	private static readonly StringName Style = "focus";

	private readonly AccentPulse _pulse = new();
	// The box that last got the focus, and our own copy of its outline.
	private Control _box;
	private StyleBoxFlat _outline;

	public override void _Ready()
	{
		GetViewport().GuiFocusChanged += OnFocusChanged;
	}

	public override void _Process(double delta)
	{
		if (!IsInstanceValid(_box) || !_box.HasFocus())
			return;

		_pulse.Update(delta);
		_outline.BorderColor = _pulse.Color;
	}

	private void OnFocusChanged(Control focused)
	{
		if (IsInstanceValid(_box))
			_box.RemoveThemeStyleboxOverride(Style);

		_box = focused is LineEdit or TextEdit ? focused : null;
		if (_box is null)
			return;

		// A copy, as the theme's own is shared by every box.
		_outline = (StyleBoxFlat)_box.GetThemeStylebox(Style).Duplicate();
		// Every time from the plain accent, so a button switched on with it keeps step.
		_pulse.Restart();
		_outline.BorderColor = _pulse.Color;
		_box.AddThemeStyleboxOverride(Style, _outline);
	}
}
