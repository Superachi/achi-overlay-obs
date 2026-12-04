using System;
using Godot;

// A button that switches on and off, and stays highlighted while on.
public partial class ToggleButton : ActionButton
{
	// Godot needs a constructor without parameters.
	public ToggleButton() { }

	// onToggled gets true when switched on, false when switched off.
	public ToggleButton(MenuEntry entry, Action<bool> onToggled) : base(entry)
	{
		Button.ToggleMode = true;
		Button.Toggled += on => onToggled(on);
	}
}
