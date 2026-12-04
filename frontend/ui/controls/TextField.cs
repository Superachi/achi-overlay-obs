using System;
using Godot;

// A box to type a line of text in, as wide as its row. Enter or clicking elsewhere applies
// it, Escape brings the old value back.
public partial class TextField : HBoxContainer
{
	private readonly LineEdit _box = new() { SizeFlagsHorizontal = SizeFlags.ExpandFill };
	private readonly Func<string> _get;
	private readonly Action<string> _set;

	// Godot needs a constructor without parameters.
	public TextField() { }

	// get is asked for the text to show, set is given what was typed.
	public TextField(Func<string> get, Action<string> set, string tooltip = null)
	{
		_get = get;
		_set = set;
		_box.Text = get();

		AddChild(_box);
		Tooltip.Attach(_box, tooltip);
	}

	public override void _Ready()
	{
		_box.TextSubmitted += _ => _box.ReleaseFocus();
		// Every way of ending the typing passes here.
		_box.FocusExited += Apply;
		_box.GuiInput += OnTextInput;
	}

	// Clicking something that can't take the focus has to end the typing too.
	public override void _Input(InputEvent @event)
	{
		if (@event is InputEventMouseButton { Pressed: true } click && _box.HasFocus()
			&& !_box.GetGlobalRect().HasPoint(click.Position))
		{
			_box.ReleaseFocus();
		}
	}

	// Follows changes made elsewhere, such as an undo, but not while typing.
	public override void _Process(double delta)
	{
		// Only when different, as setting the text moves the caret.
		if (!_box.HasFocus() && _box.Text != _get())
			_box.Text = _get();
	}

	private void Apply()
	{
		if (_box.Text != _get())
			_set(_box.Text);
	}

	private void OnTextInput(InputEvent @event)
	{
		if (!@event.IsActionPressed("ui_cancel"))
			return;

		_box.Text = _get();
		_box.ReleaseFocus();
		_box.AcceptEvent();
	}
}
