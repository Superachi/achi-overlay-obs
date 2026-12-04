using System;
using Godot;

// A label and a box to type a number in, kept between a minimum and a maximum.
// Enter or clicking elsewhere applies it, Escape brings the old value back.
// Built on Godot's SpinBox, which does the parsing and clamping.
public partial class NumberField : HBoxContainer
{
	private const float LabelWidth = 70;

	private readonly SpinBox _box = new();
	private readonly Func<double> _get;
	// The text as it was before typing started.
	private string _before = "";

	// Godot needs a constructor without parameters.
	public NumberField() { }

	// get is asked for the value to show, set is given what was typed. With a
	// reset value, a button next to the box sets that.
	public NumberField(string label, double min, double max, double step,
		Func<double> get, Action<double> set, double? reset = null)
	{
		_get = get;
		_box.MinValue = min;
		_box.MaxValue = max;
		_box.Step = step;
		_box.SetValueNoSignal(get());
		_box.ValueChanged += value => set(value);

		AddChild(new Label { Text = label, CustomMinimumSize = new Vector2(LabelWidth, 0) });
		AddChild(_box);

		if (reset is double value)
		{
			AddChild(new ActionButton(new MenuEntry("", () => set(value),
				Tooltip: $"Reset to {value}", Icon: Icons.Load("rotate"))));
		}
	}

	private LineEdit Text => _box.GetLineEdit();

	public override void _Ready()
	{
		Text.FocusEntered += () => _before = Text.Text;
		Text.TextSubmitted += _ => Text.ReleaseFocus();
		Text.GuiInput += OnTextInput;
	}

	// Clicking something that can't take the focus has to end the typing too.
	public override void _Input(InputEvent @event)
	{
		if (@event is InputEventMouseButton { Pressed: true } click && Text.HasFocus()
			&& !_box.GetGlobalRect().HasPoint(click.Position))
		{
			_box.Apply();
			Text.ReleaseFocus();
		}
	}

	// Follows changes made elsewhere, such as an undo, but not while typing.
	public override void _Process(double delta)
	{
		if (!Text.HasFocus())
			_box.SetValueNoSignal(_get());
	}

	private void OnTextInput(InputEvent @event)
	{
		if (!@event.IsActionPressed("ui_cancel"))
			return;

		// Put back by hand: the SpinBox only rewrites it when the value changes,
		// and would apply the typed text on losing the focus.
		Text.Text = _before;
		Text.ReleaseFocus();
		Text.AcceptEvent();
	}
}
