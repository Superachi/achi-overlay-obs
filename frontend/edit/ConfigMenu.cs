using System;
using System.Linq;
using Godot;

// The large menu for widgets with many options: tabs, each with a list that scrolls.
// It does not block: widgets stay usable beside it.
public partial class ConfigMenu : FloatingPanel
{
	// Fixed, so it doesn't jump between tabs.
	private static readonly Vector2 MenuSize = new(480, 560);

	// Godot needs a constructor without parameters.
	public ConfigMenu() { }

	public ConfigMenu(OverlayWidget widget, ConfigTab[] tabs, Func<bool> stillWanted,
		Func<Rect2> freeArea)
		: base(WidgetTitle.Of(widget.Name), stillWanted, freeArea)
	{
		CustomMinimumSize = MenuSize;

		AddTabs(tabs);
	}

	// Escape that nothing else wanted, such as a box being typed in.
	public override void _UnhandledKeyInput(InputEvent @event)
	{
		if (!@event.IsActionPressed("ui_cancel"))
			return;

		GetViewport().SetInputAsHandled();
		Close();
	}

	// In the middle of the screen.
	protected override void Place()
	{
		Position = (FreeArea().GetCenter() - MenuSize / 2).Round();
		KeepInFreeArea();
		PivotOffset = MenuSize / 2;
	}

	// A row of buttons as in the top bar, a line, and below it the page of the
	// button that is on.
	private void AddTabs(ConfigTab[] tabs)
	{
		var buttons = new HBoxContainer();
		buttons.AddThemeConstantOverride("separation", Padding);
		Rows.AddChild(buttons);
		Rows.AddChild(new HSeparator());

		// Only one of the group can be on.
		var group = new ButtonGroup();
		foreach (ConfigTab tab in tabs)
		{
			ScrollContainer page = CreatePage(tab);
			var button = new ToggleButton(new MenuEntry(tab.Name, Tooltip: tab.Tooltip),
				on => page.Visible = on, hasDot: false)
			{ Group = group };

			buttons.AddChild(button);
			Rows.AddChild(page);

			if (tab == tabs[0])
				button.SwitchOn();
		}
	}

	// Hidden until its button is switched on.
	private static ScrollContainer CreatePage(ConfigTab tab)
	{
		var rows = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
		// Without any reset button, the labels start at the left edge.
		bool resetSpace = tab.Properties.Any(property => property is NumberProperty { Reset: not null });
		foreach (WidgetProperty property in tab.Properties)
			rows.AddChild(PropertyRow.Create(property, resetSpace));

		var page = new ScrollContainer
		{
			Visible = false,
			SizeFlagsVertical = SizeFlags.ExpandFill,
			HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
		};
		page.AddChild(rows);
		return page;
	}
}
