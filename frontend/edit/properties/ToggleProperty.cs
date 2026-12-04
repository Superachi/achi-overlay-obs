using System;

// Something on or off among a widget's properties, only in the config menu. Changing
// has to go through the edit history. The row gets a button that sets Reset.
public record ToggleProperty(string Label, Func<bool> Get, Action<bool> Set, bool Reset)
	: WidgetProperty(Label);
