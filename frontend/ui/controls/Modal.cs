using System;
using Godot;

// A box in the middle of a darkened screen, to be dealt with first.
public partial class Modal : CanvasLayer
{
	// Above the top bar (2), below tooltips (100).
	private const int ModalLayer = 50;
	private const float Width = 480;
	private const int Padding = 12;
	// The modal on screen. Only one at a time.
	private static Modal _current;

	// A ColorRect catches clicks, so nothing below it gets them.
	private readonly ColorRect _darken = new() { Color = new Color(0, 0, 0, 0.6f) };

	// Looks defined in theme.tres.
	private readonly PanelContainer _box = new()
	{
		ThemeTypeVariation = "ModalPanel",
		CustomMinimumSize = new Vector2(Width, 0),
	};

	// The darkening only fades; the box slides down as well.
	private readonly Transition _darkening;
	private readonly Transition _sliding;
	private bool _closing;

	// Godot needs a constructor without parameters.
	public Modal() { }

	public Modal(string title, string message, params Control[] buttons)
		: this(title, new Label { Text = message, AutowrapMode = TextServer.AutowrapMode.WordSmart },
			buttons)
	{
	}

	public Modal(string title, Control content, params Control[] buttons)
	{
		Layer = ModalLayer;

		AddChild(_darken);
		_darken.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
		_darkening = Transition.Attach(_darken, TransitionStyle.FadeOnly);
		_sliding = Transition.Attach(_box, TransitionStyle.Drop);
		_sliding.Hidden += QueueFree;

		var rows = new VBoxContainer();
		rows.AddThemeConstantOverride("separation", Padding);
		rows.AddChild(CreateHeader(title));
		rows.AddChild(new HSeparator());
		rows.AddChild(content);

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

	// Whether a modal keeps this node from being used, as it isn't part of it.
	public static bool Blocks(Node node) => _current is not null && !_current.IsAncestorOf(node);

	// Raised once, when closing starts, by whichever way.
	public event Action Closing;

	// A message to read, with an OK button. For telling the user something, as the log
	// is for developers.
	public static Modal Notice(string title, string message)
	{
		Modal modal = null;
		var ok = new ActionButton(new MenuEntry("OK", () => modal.Close()));
		modal = new Modal(title, message, ok);
		return modal;
	}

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

	public override void _Ready()
	{
		_darkening.Show();
		_sliding.Show();
	}

	public override void _Process(double delta)
	{
		// Fit the content.
		_box.ResetSize();
		// We centre it ourselves, as a CenterContainer would not let it slide.
		_sliding.Rest = (GetViewport().GetVisibleRect().Size - _box.Size) / 2;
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
		if (_closing)
			return;

		_closing = true;
		Closing?.Invoke();
		_darkening.Hide();
		_sliding.Hide();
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
