using System;

// One line of text in a widget's Properties panel. As with numbers, changing has
// to go through the edit history. Set may ignore text it can't use.
public record TextProperty(string Label, Func<string> Get, Action<string> Set)
	: WidgetProperty(Label);
