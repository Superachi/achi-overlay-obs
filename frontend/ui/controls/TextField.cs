using System;
using Godot;

// A label and a box to type a line of text in. Enter or clicking elsewhere applies
// it, Escape brings the old value back.
public partial class TextField : HBoxContainer
{
	private const float BoxWidth = 180;

	private readonly LineEdit _box = new() { CustomMinimumSize = new Vector2(BoxWidth, 0) };
	private readonly Func<string> _get;
	private readonly Action<string> _set;

	// Makes the box as wide as the row leaves room for.
	public bool Stretch
	{
		set => _box.SizeFlagsHorizontal = value ? SizeFlags.ExpandFill : SizeFlags.Fill;
	}

	// Godot needs a constructor without parameters.
	public TextField() { }

	// get is asked for the text to show, set is given what was typed.
	public TextField(string label, Func<string> get, Action<string> set, bool resetSpace = true)
	{
		_get = get;
		_set = set;
		_box.Text = get();

		FieldStart.AddTo(this, label, resetSpace: resetSpace);
		AddChild(_box);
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
