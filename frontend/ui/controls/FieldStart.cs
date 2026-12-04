using System;
using Godot;

// What every field row starts with: the reset button, then the label. Both have
// the same width in every row, so the boxes and sliders after them line up.
public static class FieldStart
{
	private const float LabelWidth = 115;

	// Without a reset action, the button's place is left empty.
	public static void AddTo(Control row, string label, Action reset = null, string tooltip = null)
	{
		var button = new ActionButton(new MenuEntry("", reset,
			Tooltip: tooltip, Icon: Icons.Load("rotate")));

		if (reset is null)
		{
			// Unseen and unclickable, but exactly as wide as a real one.
			button.Modulate = Colors.Transparent;
			button.MouseBehaviorRecursive = Control.MouseBehaviorRecursiveEnum.Disabled;
		}

		row.AddChild(button);
		row.AddChild(new Label { Text = label, CustomMinimumSize = new Vector2(LabelWidth, 0) });
	}
}
