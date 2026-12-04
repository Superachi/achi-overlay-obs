using System;
using Godot;

// A solid colour among a widget's properties, only in the config menu. Changing it
// has to go through the edit history. The row gets a button that sets Reset.
public record ColorProperty(string Label, Func<Color> Get, Action<Color> Set, Color Reset)
	: WidgetProperty(Label);
