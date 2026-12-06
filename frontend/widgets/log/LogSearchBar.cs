using System;
using Godot;

// The box above the log: plain words and field:value terms narrow the lines shown (see
// LogQuery). It is hidden until opened with Ctrl+F, as OBS captures the widget. Escape
// clears it; an empty bar that loses the focus hides again. With Always it stays.
public partial class LogSearchBar : HBoxContainer
{
	private readonly LineEdit _box = new()
	{
		PlaceholderText = "Search: words, level:warn, category:twitch",
		ClearButtonEnabled = true,
		SizeFlagsHorizontal = SizeFlags.ExpandFill,
	};

	private bool _always;

	public LogSearchBar()
	{
		Visible = false;
		AddChild(_box);
		_box.TextChanged += text => Changed?.Invoke(text);
		_box.GuiInput += OnBoxInput;
		_box.FocusExited += HideIfEmpty;
	}

	// Raised with the text, at every change.
	public event Action<string> Changed;

	public string Text => _box.Text;

	// Whether the bar stays visible while empty.
	public bool Always
	{
		get => _always;
		set
		{
			_always = value;
			Visible = _always || _box.Text != "" || _box.HasFocus();
		}
	}

	// A click outside ends the typing, as in a TextField.
	public override void _Input(InputEvent @event)
	{
		if (@event is InputEventMouseButton { Pressed: true } click && _box.HasFocus()
			&& !_box.GetGlobalRect().HasPoint(click.Position))
		{
			_box.ReleaseFocus();
		}
	}

	// Shows the bar and takes the typing.
	public void Open()
	{
		Visible = true;
		_box.GrabFocus();
		_box.SelectAll();
	}

	// Empties the bar, which brings every line back, and hides it unless it is Always.
	public void Close()
	{
		_box.ReleaseFocus();
		if (_box.Text != "")
		{
			_box.Text = "";
			Changed?.Invoke("");
		}

		Visible = _always;
	}

	private void OnBoxInput(InputEvent @event)
	{
		if (@event.IsActionPressed("ui_cancel"))
		{
			Close();
			_box.AcceptEvent();
		}
	}

	private void HideIfEmpty()
	{
		if (_box.Text == "" && !_always)
			Visible = false;
	}
}
