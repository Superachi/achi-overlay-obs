using System;
using Godot;

// One setting: its name on a line of its own, above the controls that change it.
// A button has no such line.
public static class PropertyRow
{
	// resetSpace says whether a number without a reset button leaves its place empty.
	// Text never does: it starts at the left edge, under its name.
	public static Control Create(WidgetProperty property, bool resetSpace)
	{
		var setting = new VBoxContainer();
		// A button carries its own name, and is only as wide as that.
		if (property is ButtonProperty button)
		{
			setting.AddChild(CreateButton(button));
			return setting;
		}

		// A long name wraps, so it never widens the list.
		setting.AddChild(new Label
		{
			Text = property.Label,
			AutowrapMode = TextServer.AutowrapMode.WordSmart,
		});
		setting.AddChild(CreateControls(property, resetSpace));
		return setting;
	}

	private static ActionButton CreateButton(ButtonProperty property)
	{
		return new ActionButton(new MenuEntry(property.Label, property.Press))
		{
			SizeFlagsHorizontal = Control.SizeFlags.ShrinkBegin,
		};
	}

	private static Control CreateControls(WidgetProperty property, bool resetSpace)
	{
		return property switch
		{
			NumberProperty number => new NumberField(number.Min, number.Max, number.Step,
				number.Get, number.Set, number.Reset, number.Preview, resetSpace),
			RangeProperty range => new RangeField(range),
			TextProperty { Multiline: true } area => new TextArea(area.Get, area.Set, area.Tooltip),
			TextProperty text => new TextField(text.Get, text.Set, text.Tooltip),
			FileProperty file => new FileField(file),
			ColorProperty color => new ColorField(color.Get, color.Set, color.Preview, color.Reset),
			ChoiceProperty choice => new ChoiceField(choice.Choices, choice.Get, choice.Set,
				choice.Reset),
			ToggleProperty toggle => new ToggleField(toggle.Get, toggle.Set, toggle.Reset),
			_ => throw new ArgumentException($"No row for {property.GetType().Name}")
		};
	}
}
