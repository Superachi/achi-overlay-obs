using System;
using Godot;

// The control that shows and changes one property.
public static class PropertyRow
{
	// The name, then the controls on the same line.
	public static Control Create(WidgetProperty property)
	{
		return CreateControls(property, property.Label);
	}

	// The name on a line of its own, above the controls, for lists that scroll.
	// resetSpace says whether a number without a reset button leaves its place empty.
	// Text never does: it starts at the left edge, under its name.
	public static Control CreateStacked(WidgetProperty property, bool resetSpace)
	{
		var setting = new VBoxContainer();
		// A long name wraps, so it never widens the list.
		setting.AddChild(new Label
		{
			Text = property.Label,
			AutowrapMode = TextServer.AutowrapMode.WordSmart,
		});

		Control controls = property is TextProperty { Multiline: true } area
			? new TextArea(area.Get, area.Set)
			: CreateControls(property, null, resetSpace && property is NumberProperty);
		if (controls is NumberField field)
			field.WheelNeedsFocus = true;
		else if (controls is TextField text)
			text.Stretch = true;

		setting.AddChild(controls);
		return setting;
	}

	// Without a label, the row has no name of its own.
	private static Control CreateControls(WidgetProperty property, string label,
		bool resetSpace = true)
	{
		return property switch
		{
			NumberProperty number => new NumberField(label, number.Min, number.Max,
				number.Step, number.Get, number.Set, number.Reset, number.Preview, resetSpace),
			TextProperty text => new TextField(label, text.Get, text.Set, resetSpace),
			_ => throw new ArgumentException($"No row for {property.GetType().Name}")
		};
	}
}
