using System;
using Godot;

// A box for text of several lines, resized by dragging its bottom right corner. It
// sets its own height; for the width, whatever holds it has to make room.
// Clicking elsewhere applies the text, Escape brings the old one back.
public partial class TextArea : HBoxContainer
{
	private const float SmallestHeight = 60;

	private readonly TextEdit _box = new()
	{
		CustomMinimumSize = new Vector2(0, SmallestHeight),
		SizeFlagsHorizontal = SizeFlags.ExpandFill,
		WrapMode = TextEdit.LineWrappingMode.Boundary,
	};
	private readonly Func<string> _get;
	private readonly Action<string> _set;

	// The box on the screen.
	public Rect2 BoxRect => _box.GetGlobalRect();

	public event Action DragStarted;
	// Where the box's corner is wanted on the screen.
	public event Action<Vector2> CornerDragged;

	// Godot needs a constructor without parameters.
	public TextArea() { }

	// get is asked for the text to show, set is given what was typed.
	public TextArea(Func<string> get, Action<string> set, string tooltip = null)
	{
		_get = get;
		_set = set;
		_box.Text = get();

		AddChild(_box);
		Tooltip.Attach(_box, tooltip);

		var grip = new ResizeGrip(ResizeTo, () => DragStarted?.Invoke());
		_box.AddChild(grip);
		// Offsets by hand: the preset would ignore the custom minimum size and put
		// the grip just outside the box, where it can't be reached.
		grip.SetAnchorsPreset(LayoutPreset.BottomRight);
		grip.OffsetLeft = -grip.CustomMinimumSize.X;
		grip.OffsetTop = -grip.CustomMinimumSize.Y;
	}

	public override void _Ready()
	{
		// Every way of ending the typing passes here.
		_box.FocusExited += Apply;
		_box.GuiInput += OnTextInput;
	}

	// Clicking something that can't take the focus has to end the typing too.
	public override void _Input(InputEvent @event)
	{
		if (@event is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left } click
			&& _box.HasFocus() && !_box.GetGlobalRect().HasPoint(click.Position))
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

	// Sets the height. The width follows the row.
	private void ResizeTo(Vector2 corner)
	{
		float height = Mathf.Max(corner.Y - _box.GlobalPosition.Y, SmallestHeight);
		_box.CustomMinimumSize = new Vector2(0, Mathf.Round(height));
		CornerDragged?.Invoke(new Vector2(corner.X, _box.GlobalPosition.Y + height));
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
