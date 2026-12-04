using System;

// One of a few choices among a widget's properties, only in the config menu. Get and
// Set use the choice's place in the list, as does Reset, which the row gets a button
// for. Changing has to go through the edit history.
public record ChoiceProperty(string Label, string[] Choices, Func<int> Get, Action<int> Set,
	int Reset) : WidgetProperty(Label);
