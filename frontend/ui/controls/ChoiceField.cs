using System;
using System.Linq;
using Godot;

// A reset button, then our toggle buttons as radio buttons, one per choice, side by
// side. What doesn't fit goes on a next line, with the reset button as high as them all.
public partial class ChoiceField : HBoxContainer
{
	private readonly ToggleButton[] _buttons;
	private readonly Func<int> _get;

	// Godot needs a constructor without parameters.
	public ChoiceField() { }

	public ChoiceField(string[] choices, Func<int> get, Action<int> set, int reset)
	{
		_get = get;
		FieldStart.AddTo(this, () => set(reset), $"Reset to {choices[reset]}");

		var list = new HFlowContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
		AddChild(list);

		// Only one of the group can be on.
		var group = new ButtonGroup();
		_buttons = choices.Select((choice, index) => new ToggleButton(new MenuEntry(choice),
			on =>
			{
				if (on)
					set(index);
			}, dotLeft: true)
		{ Group = group }).ToArray();

		foreach (ToggleButton button in _buttons)
			list.AddChild(button);

		_buttons[get()].SwitchOn();
	}

	// Follows changes made elsewhere, such as an undo. That calls set with the choice
	// there already is, which changes nothing.
	public override void _Process(double delta)
	{
		_buttons[_get()].SwitchOn();
	}
}
