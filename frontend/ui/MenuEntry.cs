using System;

// Describes a button, dropdown or menu line: its text, either what choosing it
// does or the entries of its menu, and an optional tooltip.
public record MenuEntry(string Label, Action OnPressed = null,
	MenuEntry[] Children = null, string Tooltip = null);
