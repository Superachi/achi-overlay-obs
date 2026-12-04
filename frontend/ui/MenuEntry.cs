using System;

// One line in a dropdown: its text, and either what choosing it does
// or the entries of its submenu.
public record MenuEntry(string Label, Action OnPressed = null, MenuEntry[] Children = null);
