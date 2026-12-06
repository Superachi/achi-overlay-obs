using System;

// One number in a widget's Properties panel: how to read it, and how to change
// it. Changing has to go through the edit history. With a Reset value, the row
// gets a button that sets it. With Preview, which changes without recording,
// it gets a slider. Set is told when a change is part of a run of scrolling.
public record NumberProperty(string Label, double Min, double Max, double Step,
	Func<double> Get, Action<double, bool> Set, double? Reset = null,
	Action<double> Preview = null) : WidgetProperty(Label)
{
	// If given, the largest value as it is now, for a row whose limit changes, such as
	// with the loaded image. Max is then only the most it can ever be.
	public Func<double> CurrentMax { get; init; }

	// The same for the smallest value.
	public Func<double> CurrentMin { get; init; }
}
