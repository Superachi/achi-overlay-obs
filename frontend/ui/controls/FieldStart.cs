using System;
using Godot;

// The reset button a number's row starts with.
public static class FieldStart
{
	// Without a reset action, the button's place is left empty, so that the boxes
	// of rows with and without one line up. resetSpace false leaves it out.
	public static void AddTo(Control row, Action reset = null, string tooltip = null,
		bool resetSpace = true)
	{
		if (reset is not null || resetSpace)
			row.AddChild(CreateReset(reset, tooltip));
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
