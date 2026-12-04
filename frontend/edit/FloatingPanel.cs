using System;
using Godot;

// A box on the screen that belongs to a widget, with a title bar to drag it by and
// a close button. It fades and grows in and out, like our menus.
public abstract partial class FloatingPanel : PanelContainer
{
	protected const int Padding = 8;
	private readonly Func<bool> _stillWanted;
	private readonly Transition _transition;
	private HBoxContainer _header;
	// From the mouse to our top-left corner while being dragged, or else null.
	private Vector2? _grabOffset;

	// Subclasses add their content below the title bar.
	protected VBoxContainer Rows { get; } = new();
	protected Func<Rect2> FreeArea { get; }

	// Godot needs a constructor without parameters.
	protected FloatingPanel() { }

	// The panel closes once stillWanted returns false. A large title is bigger and
	// in the middle.
	protected FloatingPanel(string title, Func<bool> stillWanted, Func<Rect2> freeArea,
		bool largeTitle = false)
	{
		FreeArea = freeArea;
		_stillWanted = stillWanted;
		_transition = Transition.Attach(this, TransitionStyle.Pop);
		_transition.Hidden += QueueFree;
		// Looks defined in theme.tres.
		ThemeTypeVariation = "ModalPanel";

		_header = CreateHeader(title, largeTitle);
		Rows.AddChild(_header);

		var margin = new MarginContainer();
		foreach (string side in new[] { "left", "top", "right", "bottom" })
			margin.AddThemeConstantOverride($"margin_{side}", Padding);

		margin.AddChild(Rows);
		AddChild(margin);
	}

	// Placed once, so it doesn't move away from the mouse while scaling.
	public override void _Ready()
	{
		Place();
		_transition.Show();
	}

	public override void _Process(double delta)
	{
		if (!_stillWanted())
			Close();

		// The top bar may have been dragged to the other edge.
		KeepInFreeArea();
	}

	// What the controls on the title bar leave arrives here.
	public override void _GuiInput(InputEvent @event)
	{
		if (@event is InputEventMouseButton { ButtonIndex: MouseButton.Left } click)
		{
			// The title bar includes the space above it.
			bool onTitle = click.Position.Y <= Padding + _header.Size.Y;
			_grabOffset = click.Pressed && onTitle ? Position - click.GlobalPosition : null;
		}
		else if (@event is InputEventMouseMotion motion && _grabOffset is Vector2 offset)
		{
			// A release we never got, such as after another program took over.
			if (!motion.ButtonMask.HasFlag(MouseButtonMask.Left))
			{
				_grabOffset = null;
				return;
			}

			Position = motion.GlobalPosition + offset;
			KeepInFreeArea();
		}
	}

	// Fades out first, and removes itself when it is gone.
	public void Close()
	{
		_transition.Hide();
	}

	// Where the panel opens. Sets Position, and PivotOffset to grow from.
	protected abstract void Place();

	protected void KeepInFreeArea()
	{
		Rect2 free = FreeArea();
		Position = Position.Clamp(free.Position, (free.End - Size).Max(free.Position)).Round();
	}

	// The title, and a close button on the right.
	private HBoxContainer CreateHeader(string title, bool large)
	{
		var header = new HBoxContainer { MouseDefaultCursorShape = CursorShape.Move };
		var label = new Label { Text = title, SizeFlagsHorizontal = SizeFlags.ExpandFill };

		if (large)
		{
			label.ThemeTypeVariation = "WindowTitle";
			label.HorizontalAlignment = HorizontalAlignment.Center;
			// As wide as the close button, so the title is in the true middle.
			header.AddChild(CreateSpacer());
		}

		header.AddChild(label);
		header.AddChild(CreateCloseButton(Close));
		return header;
	}

	private static ActionButton CreateCloseButton(Action close)
	{
		return new ActionButton(new MenuEntry("", close,
			Tooltip: close is null ? null : "Close", Icon: Icons.Load("xmark")));
	}

	// An unseen and unclickable close button.
	private static ActionButton CreateSpacer()
	{
		ActionButton spacer = CreateCloseButton(null);
		spacer.Modulate = Colors.Transparent;
		spacer.MouseBehaviorRecursive = MouseBehaviorRecursiveEnum.Disabled;
		return spacer;
	}
}
