using System;

// A live level meter among a widget's properties, only in the config menu. It shows the
// microphone's level, with a line at Threshold if given. Active says whether the widget
// wants the level at all: a hidden widget must not keep the microphone open just because its
// settings are. It asks for the microphone only while its page is on screen.
public record MeterProperty(string Label, Func<float?> Threshold, Func<bool> Active)
	: WidgetProperty(Label);
