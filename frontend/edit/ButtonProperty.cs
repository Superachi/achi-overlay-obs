using System;

// A button among a widget's properties, only in the config menu. It changes no
// setting, so there is nothing to undo. The label is the button's text.
public record ButtonProperty(string Label, Action Press) : WidgetProperty(Label);
