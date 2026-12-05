using System;
using Godot;

// A range: a box for the lowest and one for the highest, with a slider below that
// has a handle for each. A number past the other pushes it along.
public partial class RangeField : VBoxContainer
{
	// Godot needs a constructor without parameters.
	public RangeField() { }

	public RangeField(RangeProperty range)
	{
		var boxes = new HBoxContainer();
		FieldStart.AddTo(boxes, () => range.Set(range.Reset, false),
			$"Reset to {range.Reset.X} to {range.Reset.Y}");

		boxes.AddChild(new NumberField(range.Min, range.Max, range.Step,
			() => range.Get().X,
			(low, scrolled) => range.Set(
				new Vector2((float)low, Math.Max(range.Get().Y, (float)low)), scrolled),
			resetSpace: false));
		boxes.AddChild(new Label { Text = "–" });
		boxes.AddChild(new NumberField(range.Min, range.Max, range.Step,
			() => range.Get().Y,
			(high, scrolled) => range.Set(
				new Vector2(Math.Min(range.Get().X, (float)high), (float)high), scrolled),
			resetSpace: false));

		AddChild(boxes);
		AddChild(new RangeSlider(range));
	}
}
