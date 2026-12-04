using System;

// One line of text in a widget's Properties panel. As with numbers, changing has
// to go through the edit history. Set may ignore text it can't use. Multiline gives
// a box of several lines, only in the config menu, as is the tooltip.
public record TextProperty(string Label, Func<string> Get, Action<string> Set,
	bool Multiline = false, string Tooltip = null)
	: WidgetProperty(Label);
