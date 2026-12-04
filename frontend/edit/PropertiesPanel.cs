using System;
using Godot;

// A small panel next to a widget with its values, so changes are seen at once.
// It fades and grows in and out, like our menus.
public partial class PropertiesPanel : PanelContainer
{
	private const float Gap = 12;
	private const int Padding = 8;
	private readonly OverlayWidget _widget;
	private readonly Func<bool> _stillWanted;
	private readonly Transition _transition;

	// Godot needs a constructor without parameters.
	public PropertiesPanel() { }

	// The panel closes once stillWanted returns false.
	public PropertiesPanel(OverlayWidget widget, WidgetProperty[] properties, Func<bool> stillWanted)
	{
		_widget = widget;
		_stillWanted = stillWanted;
		_transition = Transition.Attach(this, TransitionStyle.Pop);
		_transition.Hidden += QueueFree;
		// Looks defined in theme.tres.
		ThemeTypeVariation = "ModalPanel";

		var rows = new VBoxContainer();
		rows.AddChild(CreateHeader(widget.Name));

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
		Vector2 size = GetCombinedMinimumSize();
		Vector2 screen = GetViewportRect().Size;
		Rect2 bounds = _widget.Bounds;

		// Right of the widget, or left of it where the screen ends.
		bool fitsRight = bounds.End.X + Gap + size.X <= screen.X;
		var wanted = new Vector2(
			fitsRight ? bounds.End.X + Gap : bounds.Position.X - Gap - size.X,
			bounds.Position.Y);

		Position = wanted.Clamp(Vector2.Zero, screen - size).Round();
		// Grow out of the corner nearest the widget.
		PivotOffset = new Vector2(fitsRight ? 0 : size.X, 0);
		_transition.Show();
	}

	public override void _Process(double delta)
	{
		if (!_stillWanted())
			Close();
	}

	// Fades out first, and removes itself when it is gone.
	public void Close()
	{
		_transition.Hide();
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
		var header = new HBoxContainer();
		header.AddChild(new Label { Text = title, SizeFlagsHorizontal = SizeFlags.ExpandFill });
		header.AddChild(new ActionButton(new MenuEntry("", Close,
			Tooltip: "Close", Icon: Icons.Load("xmark"))));
		return header;
	}
}
