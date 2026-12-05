using System;
using Godot;

// A lowest and a highest number, as X and Y of a Vector2. Set and Preview work as
// in NumberProperty, and there is always a slider.
public record RangeProperty(string Label, double Min, double Max, double Step,
	Func<Vector2> Get, Action<Vector2, bool> Set, Action<Vector2> Preview,
	Vector2 Reset) : WidgetProperty(Label);
