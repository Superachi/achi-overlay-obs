using System;

// One line in a dropdown: its text and what choosing it does.
public record MenuEntry(string Label, Action OnPressed = null);
