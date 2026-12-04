using System;
using Godot;

// A box in the middle of a darkened screen, to be dealt with first.
public partial class Modal : CanvasLayer
{
	// Above the top bar (1), below tooltips (100).
	private const int ModalLayer = 50;
	private const float Width = 480;
	private const int Padding = 12;
	// How far above the centre it starts, and goes back to.
	private const float SlideDistance = 60;
	private const float AnimationSpeed = 20;

	// The modal on screen. Only one at a time.
	private static Modal _current;

	// A ColorRect catches clicks, so nothing below it gets them.
	private readonly ColorRect _darken = new() { Color = new Color(0, 0, 0, 0.6f) };
	// 0 is gone, 1 is fully shown.
	private readonly SmoothValue _shown = new(AnimationSpeed);

	// Looks defined in theme.tres.
	private readonly PanelContainer _box = new()
	{
		ThemeTypeVariation = "ModalPanel",
		CustomMinimumSize = new Vector2(Width, 0),
	};

	// Godot needs a constructor without parameters.
	public Modal() { }

	public Modal(string title, string message, params Control[] buttons)
	{
		Layer = ModalLayer;

		AddChild(_darken);
		_darken.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
		_darken.Modulate = Colors.Transparent;
		_box.Modulate = Colors.Transparent;
		_shown.Target = 1;

		var rows = new VBoxContainer();
		rows.AddThemeConstantOverride("separation", Padding);
		rows.AddChild(CreateHeader(title));
		rows.AddChild(new HSeparator());
		rows.AddChild(new Label { Text = message, AutowrapMode = TextServer.AutowrapMode.WordSmart });

		if (buttons.Length > 0)
			rows.AddChild(CreateButtonRow(buttons));

		var margin = new MarginContainer();
		foreach (string side in new[] { "left", "top", "right", "bottom" })
			margin.AddThemeConstantOverride($"margin_{side}", Padding);

		margin.AddChild(rows);
		_box.AddChild(margin);
		AddChild(_box);
	}

	// Other parts of the overlay stop reacting while this is true.
	public static bool IsOpen => _current is not null;

	// A question with Cancel and a button that goes ahead.
	public static Modal Confirm(string title, string message, string confirmLabel,
		Action onConfirm, string style = null)
	{
		Modal modal = null;
		var cancel = new ActionButton(new MenuEntry("Cancel", () => modal.Close()));
		var confirm = new ActionButton(new MenuEntry(confirmLabel, () =>
		{
			modal.Close();
			onConfirm();
		}, Style: style));

		modal = new Modal(title, message, cancel, confirm);
		return modal;
	}

	public override void _EnterTree()
	{
		if (_current is null)
		{
			_current = this;
			return;
		}

		// A second one is not opened.
		Visible = false;
		QueueFree();
	}

	public override void _ExitTree()
	{
		if (_current == this)
			_current = null;
	}

	public override void _Process(double delta)
	{
		// Fit the content.
		_box.ResetSize();
		Animate(delta);
	}

	public override void _Input(InputEvent @event)
	{
		// Escape, by Godot's built-in action.
		if (_current != this || !@event.IsActionPressed("ui_cancel"))
			return;

		GetViewport().SetInputAsHandled();
		Close();
	}

	// Fades out first, and removes itself when it is gone.
	public void Close()
	{
		_shown.Target = 0;
	}

	private void Animate(double delta)
	{
		float shown = _shown.Update(delta);
		var fade = new Color(1, 1, 1, shown);

		_darken.Modulate = fade;
		_box.Modulate = fade;

		// Slides down into the centre. We place it ourselves, as a
		// CenterContainer would not let us move it.
		Vector2 centre = (GetViewport().GetVisibleRect().Size - _box.Size) / 2;
		float above = Mathf.Lerp(SlideDistance, 0, shown);
		_box.Position = (centre - new Vector2(0, above)).Round();

		if (shown == 0 && _shown.Target == 0)
			QueueFree();
	}

	// Buttons and dropdowns, centred.
	private static HBoxContainer CreateButtonRow(Control[] buttons)
	{
		var row = new HBoxContainer { Alignment = BoxContainer.AlignmentMode.Center };
		row.AddThemeConstantOverride("separation", Padding);

		foreach (Control button in buttons)
			row.AddChild(button);

		return row;
	}

	// The title on the left, a close button on the right.
	private HBoxContainer CreateHeader(string title)
	{
		var header = new HBoxContainer();
		header.AddChild(new Label { Text = title, SizeFlagsHorizontal = Control.SizeFlags.ExpandFill });
		header.AddChild(new ActionButton(new MenuEntry("", Close,
			Tooltip: "Close", Icon: Icons.Load("xmark"))));
		return header;
	}
}
