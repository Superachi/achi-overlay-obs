using System;
using Godot;

// A small panel next to a widget with its values, so changes are seen at once.
public partial class PropertiesPanel : PanelContainer
{
	private const float Gap = 12;
	private const int Padding = 8;

	private readonly OverlayWidget _widget;
	private readonly Func<bool> _stillWanted;

	// Godot needs a constructor without parameters.
	public PropertiesPanel() { }

	// The panel removes itself once stillWanted returns false.
	public PropertiesPanel(OverlayWidget widget, NumberProperty[] properties, Func<bool> stillWanted)
	{
		_widget = widget;
		_stillWanted = stillWanted;
		// Looks defined in theme.tres.
		ThemeTypeVariation = "ModalPanel";

		var rows = new VBoxContainer();
		rows.AddChild(CreateHeader(widget.Name));

		foreach (NumberProperty property in properties)
		{
			rows.AddChild(new NumberField(property.Label, property.Min, property.Max,
				property.Step, property.Get, property.Set, property.Reset));
		}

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
	}

	public override void _Process(double delta)
	{
		if (!_stillWanted())
			QueueFree();
	}

	// The widget's name on the left, a close button on the right.
	private HBoxContainer CreateHeader(string title)
	{
		var header = new HBoxContainer();
		header.AddChild(new Label { Text = title, SizeFlagsHorizontal = SizeFlags.ExpandFill });
		header.AddChild(new ActionButton(new MenuEntry("", QueueFree,
			Tooltip: "Close", Icon: Icons.Load("xmark"))));
		return header;
	}
}
