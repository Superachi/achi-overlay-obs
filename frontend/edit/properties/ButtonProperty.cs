using System;

// A button among a widget's properties, only in the config menu. It is no setting of its
// own: what it changes, it records for undo itself. The label is the button's text.
public record ButtonProperty(string Label, Action Press) : WidgetProperty(Label);
