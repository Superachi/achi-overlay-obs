using System;
using Godot;

// What every field row starts with: the reset button, then the label. Both have
// the same width in every row, so the boxes and sliders after them line up.
public static class FieldStart
{
	private const float LabelWidth = 135;

	// Without a reset action, the button's place is left empty, unless resetSpace
	// is false. Without a label, for rows named elsewhere, none is added.
	public static void AddTo(Control row, string label, Action reset = null, string tooltip = null,
		bool resetSpace = true)
	{
		if (reset is not null || resetSpace)
			row.AddChild(CreateReset(reset, tooltip));

		if (label is not null)
			row.AddChild(new Label { Text = label, CustomMinimumSize = new Vector2(LabelWidth, 0) });
	}

	private static ActionButton CreateReset(Action reset, string tooltip)
	{
		var button = new ActionButton(new MenuEntry("", reset,
			Tooltip: tooltip, Icon: Icons.Load("rotate")));

		if (reset is null)
		{
			// Unseen and unclickable, but exactly as wide as a real one.
			button.Modulate = Colors.Transparent;
			button.MouseBehaviorRecursive = Control.MouseBehaviorRecursiveEnum.Disabled;
		}

		return button;
	}
}
