using System;

// One number in a widget's Properties panel: how to read it, and how to change
// it. Changing has to go through the edit history. With a Reset value, the row
// gets a button that sets it. With Preview, which changes without recording,
// it gets a slider.
public record NumberProperty(string Label, double Min, double Max, double Step,
	Func<double> Get, Action<double> Set, double? Reset = null,
	Action<double> Preview = null);
