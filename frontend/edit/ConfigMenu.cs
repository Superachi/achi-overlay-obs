using System;
using System.Linq;
using Godot;

// The large menu for widgets with many options: tabs, each with a list that scrolls.
// It does not block: widgets stay usable beside it.
public partial class ConfigMenu : FloatingPanel
{
	// The size it opens with, and the smallest. Never changed by switching tabs.
	private static readonly Vector2 MenuSize = new(480, 560);
	// Between settings, which are two lines each.
	private const int SettingGap = 12;

	// Godot needs a constructor without parameters.
	public ConfigMenu() { }

	public ConfigMenu(OverlayWidget widget, ConfigTab[] tabs, Func<bool> stillWanted,
		Func<Rect2> freeArea)
		: base($"{WidgetTitle.Of(widget.Name)} - Properties", stillWanted, freeArea, largeTitle: true)
	{
		CustomMinimumSize = MenuSize;

		Rows.AddChild(new HSeparator());
		AddTabs(tabs);
		// Ends the list, and its scrollbar, above the grip.
		Rows.AddChild(new Control { CustomMinimumSize = new Vector2(0, Padding / 2) });
		// Last, so it is on top in its corner.
		AddChild(new ResizeGrip(ResizeTo));
	}

	// The open tab's settings pop in along with the menu.
	public override void _Ready()
	{
		base._Ready();

		foreach (SmoothScroll page in Rows.GetChildren().OfType<SmoothScroll>())
		{
			if (page.Visible)
				PopInSequence.Play(page);

			// From now on, each time its tab is selected.
			page.VisibilityChanged += () =>
			{
				if (page.Visible)
					PopInSequence.Play(page);
			};
		}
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

	// Moves the bottom right corner, within the free part of the screen.
	private void ResizeTo(Vector2 corner)
	{
		Vector2 largest = (FreeArea().End - Position).Max(MenuSize);
		Vector2 size = (corner - Position).Clamp(MenuSize, largest).Round();

		// The minimum too, or the container would not keep it.
		CustomMinimumSize = size;
		Size = size;
		PivotOffset = size / 2;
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
			SmoothScroll page = CreatePage(tab);
			var button = new ToggleButton(new MenuEntry(tab.Name, Tooltip: tab.Tooltip),
				on => page.Visible = on, hasDot: false)
			{ Group = group };

			buttons.AddChild(button);
			Rows.AddChild(page);

			if (tab == tabs[0])
				button.SwitchOn();
		}
	}

	// Keeps the rows clear of the scrollbar, only while there is one.
	private static MarginContainer PadFromScrollBar(Control rows, ScrollBar bar)
	{
		var padded = new MarginContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
		padded.AddChild(rows);

		void Apply() => padded.AddThemeConstantOverride("margin_right", bar.Visible ? Padding : 0);
		bar.VisibilityChanged += Apply;
		Apply();
		return padded;
	}

	// While a text box is dragged larger than the menu, the menu grows with it, and
	// back again, but never below the size it had when the drag started.
	private void GrowWith(TextArea area)
	{
		Vector2 start = default;
		// What the menu needs right of and below the box.
		Vector2 margin = default;

		area.DragStarted += () =>
		{
			start = Size;
			margin = new Vector2(Position.X + Size.X - area.BoxRect.End.X, Padding);
		};
		area.CornerDragged += corner => ResizeTo(Position + start.Max(corner + margin - Position));
	}

	// A faded title, then each setting with its name above its controls.
	private void AddGroup(VBoxContainer rows, ConfigGroup group)
	{
		var title = new Label { Text = group.Title, ThemeTypeVariation = "GroupTitle" };
		rows.AddChild(new PopInSlot(title));

		// Without any reset button, the number boxes start at the left edge.
		bool resetSpace = group.Properties.Any(property => property is NumberProperty { Reset: not null });
		foreach (WidgetProperty property in group.Properties)
		{
			Control setting = PropertyRow.CreateStacked(property, resetSpace);
			rows.AddChild(new PopInSlot(setting));

			if (setting.GetChild(1) is TextArea area)
				GrowWith(area);
		}
	}

	// Hidden until its button is switched on.
	private SmoothScroll CreatePage(ConfigTab tab)
	{
		var rows = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
		rows.AddThemeConstantOverride("separation", SettingGap);
		foreach (ConfigGroup group in tab.Groups)
		{
			if (group != tab.Groups[0])
				rows.AddChild(new HSeparator());

			AddGroup(rows, group);
		}

		var page = new SmoothScroll
		{
			Visible = false,
			SizeFlagsVertical = SizeFlags.ExpandFill,
			HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
		};
		page.AddChild(PadFromScrollBar(rows, page.GetVScrollBar()));
		return page;
	}
}
