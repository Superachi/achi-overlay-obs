using System;
using Godot;

// A solid colour among a widget's properties, only in the config menu. Changing it
// has to go through the edit history. Preview shows a colour while it is being picked,
// without recording it. The row gets a button that sets Reset.
public record ColorProperty(string Label, Func<Color> Get, Action<Color> Set,
	Action<Color> Preview, Color Reset)
	: WidgetProperty(Label);
