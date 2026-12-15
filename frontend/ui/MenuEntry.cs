using System;
using Godot;

// Describes a button, dropdown or menu line: its text, either what choosing it
// does or the entries of its menu, and an optional tooltip, icon and style (the
// name of a theme type variation, used by buttons and menu lines).
public record MenuEntry(string Label, Action OnPressed = null,
	MenuEntry[] Children = null, string Tooltip = null, Texture2D Icon = null,
	string Style = null)
{
	// A thin line between groups of lines in a PopupList. Compared by reference.
	public static readonly MenuEntry Separator = new("-");

	public bool IsSeparator => ReferenceEquals(this, Separator);
}
