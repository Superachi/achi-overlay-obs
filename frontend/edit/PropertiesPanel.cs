using System;
using Godot;

// A small panel next to a widget with its values, so changes are seen at once.
// Without room beside the widget, it opens at the mouse instead.
// It can be dragged by its title.
// It fades and grows in and out, like our menus.
public partial class PropertiesPanel : PanelContainer
{
	private const float Gap = 12;
	private const int Padding = 8;
	private readonly OverlayWidget _widget;
	private readonly Func<bool> _stillWanted;
	private readonly Transition _transition;
	private readonly Func<Rect2> _freeArea;
	private HBoxContainer _header;
	// From the mouse to our top-left corner while being dragged, or else null.
	private Vector2? _grabOffset;

	// Godot needs a constructor without parameters.
	public PropertiesPanel() { }

	// The panel closes once stillWanted returns false.
	public PropertiesPanel(OverlayWidget widget, WidgetProperty[] properties, Func<bool> stillWanted,
		Func<Rect2> freeArea)
	{
		_freeArea = freeArea;
		_widget = widget;
		_stillWanted = stillWanted;
		_transition = Transition.Attach(this, TransitionStyle.Pop);
		_transition.Hidden += QueueFree;
		// Looks defined in theme.tres.
		ThemeTypeVariation = "ModalPanel";

		var rows = new VBoxContainer();
		_header = CreateHeader(WidgetTitle.Of(widget.Name));
		rows.AddChild(_header);

		foreach (WidgetProperty property in properties)
			rows.AddChild(CreateRow(property));

		var margin = new MarginContainer();
		foreach (string side in new[] { "left", "top", "right", "bottom" })
			margin.AddThemeConstantOverride($"margin_{side}", Padding);

		margin.AddChild(rows);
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

	// Right of the widget, or left of it, or else by the mouse.
	private void Place()
	{
		Vector2 size = GetCombinedMinimumSize();
		Rect2 free = _freeArea();
		Rect2 bounds = _widget.Bounds;

		bool fitsRight = bounds.End.X + Gap + size.X <= free.End.X;
		bool fitsLeft = bounds.Position.X - Gap - size.X >= free.Position.X;

		Vector2 wanted;
		if (fitsRight)
			wanted = new Vector2(bounds.End.X + Gap, bounds.Position.Y);
		else if (fitsLeft)
			wanted = new Vector2(bounds.Position.X - Gap - size.X, bounds.Position.Y);
		else
			wanted = GetViewport().GetMousePosition();

		Position = wanted.Round();
		KeepInFreeArea();
		// Grow out of the corner nearest what we belong to.
		PivotOffset = new Vector2(!fitsRight && fitsLeft ? size.X : 0, 0);
	}

	private void KeepInFreeArea()
	{
		Rect2 free = _freeArea();
		Position = Position.Clamp(free.Position, (free.End - Size).Max(free.Position)).Round();
	}

	private static Control CreateRow(WidgetProperty property)
	{
		return property switch
		{
			NumberProperty number => new NumberField(number.Label, number.Min, number.Max,
				number.Step, number.Get, number.Set, number.Reset, number.Preview),
			TextProperty text => new TextField(text.Label, text.Get, text.Set),
			_ => throw new ArgumentException($"No row for {property.GetType().Name}")
		};
	}

	// The widget's name on the left, a close button on the right.
	private HBoxContainer CreateHeader(string title)
	{
		var header = new HBoxContainer { MouseDefaultCursorShape = CursorShape.Move };
		header.AddChild(new Label { Text = title, SizeFlagsHorizontal = SizeFlags.ExpandFill });
		header.AddChild(new ActionButton(new MenuEntry("", Close,
			Tooltip: "Close", Icon: Icons.Load("xmark"))));
		return header;
	}
}
