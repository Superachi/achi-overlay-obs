using System;
using Godot;

// One setting: its name on a line of its own, above the controls that change it.
// A button, also one that opens a window, has no such line.
public static class PropertyRow
{
	// A small dot after the name of a setting that has a tooltip.
	private const string TooltipMarker = "\u00A0\u00B7";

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

		if (property is ButtonsProperty buttons)
		{
			// What doesn't fit goes on a next line.
			var list = new HFlowContainer();
			foreach (ButtonProperty one in buttons.Buttons)
				list.AddChild(CreateButton(one));
			setting.AddChild(list);
			return setting;
		}

		if (property is LinkedProperty linked)
		{
			setting.AddChild(CreateButton(linked));
			return setting;
		}

		// A long name wraps, so it never widens the list.
		setting.AddChild(CreateName(property));
		setting.AddChild(CreateControls(property, resetSpace));
		return setting;
	}

	// The name, with a dot after it when there is a tooltip. The label passes the
	// mouse on, so scrolling over it still scrolls the list.
	private static Label CreateName(WidgetProperty property)
	{
		bool hasTooltip = !string.IsNullOrEmpty(property.Tooltip);
		var name = new Label
		{
			Text = hasTooltip ? property.Label + TooltipMarker : property.Label,
			AutowrapMode = TextServer.AutowrapMode.WordSmart,
			MouseFilter = hasTooltip ? Control.MouseFilterEnum.Pass : Control.MouseFilterEnum.Ignore,
		};
		Tooltip.Attach(name, property.Tooltip);
		return name;
	}

	private static ActionButton CreateButton(ButtonProperty property)
	{
		return new ActionButton(new MenuEntry(property.Label, property.Press,
			Tooltip: property.Tooltip))
		{
			SizeFlagsHorizontal = Control.SizeFlags.ShrinkBegin,
		};
	}

	private static LinkedButton CreateButton(LinkedProperty property)
	{
		return new LinkedButton(property.Label, property.Window, property.Tooltip)
		{
			SizeFlagsHorizontal = Control.SizeFlags.ShrinkBegin,
		};
	}

	private static Control CreateControls(WidgetProperty property, bool resetSpace)
	{
		return property switch
		{
			NumberProperty number => new NumberField(number.Min, number.Max, number.Step,
				number.Get, number.Set, number.Reset, number.Preview, resetSpace)
			{
				CurrentMax = number.CurrentMax,
				CurrentMin = number.CurrentMin,
			},
			RangeProperty range => new RangeField(range),
			TextProperty { Multiline: true } area => new TextArea(area.Get, area.Set),
			TextProperty text => new TextField(text.Get, text.Set),
			FileProperty file => new FileField(file),
			ColorProperty color => new ColorField(color.Get, color.Set, color.Preview, color.Reset),
			ChoiceProperty choice => new ChoiceField(choice.Choices, choice.Get, choice.Set,
				choice.Reset),
			ToggleProperty toggle => new ToggleField(toggle.Get, toggle.Set, toggle.Reset),
			MeterProperty meter => new MeterField(meter),
			_ => throw new ArgumentException($"No row for {property.GetType().Name}")
		};
	}
}
