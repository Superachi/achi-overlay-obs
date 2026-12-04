using System;
using Godot;

// The control that shows and changes one property.
public static class PropertyRow
{
	// resetSpace says whether a row without a reset button leaves its place empty.
	public static Control Create(WidgetProperty property, bool resetSpace = true)
	{
		return property switch
		{
			NumberProperty number => new NumberField(number.Label, number.Min, number.Max,
				number.Step, number.Get, number.Set, number.Reset, number.Preview),
			TextProperty text => new TextField(text.Label, text.Get, text.Set, resetSpace),
			_ => throw new ArgumentException($"No row for {property.GetType().Name}")
		};
	}
}
