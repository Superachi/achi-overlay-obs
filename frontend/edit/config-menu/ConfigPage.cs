using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

// One page of the config menu: its groups of settings, in a list that scrolls.
public partial class ConfigPage : SmoothScroll
{
	private const int Padding = 8;
	// Between settings, which are two lines each.
	private const int SettingGap = 12;

	// What a search and the settings' conditions hide and show, per group.
	private readonly List<Group> _groups = [];
	private string _search = "";

	// Godot needs a constructor without parameters.
	public ConfigPage() { }

	// Hidden at first. Each text area is handed to onTextArea.
	public ConfigPage(ConfigTab tab, Action<TextArea> onTextArea)
	{
		Visible = false;
		SizeFlagsVertical = SizeFlags.ExpandFill;
		HorizontalScrollMode = ScrollMode.Disabled;


		var rows = new VBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
		rows.AddThemeConstantOverride("separation", SettingGap);
		foreach (ConfigGroup group in tab.Groups)
		{
			HSeparator separator = null;
			if (group != tab.Groups[0])
				rows.AddChild(separator = new HSeparator());

			_groups.Add(AddGroup(rows, group, separator, onTextArea));
		}

		AddChild(PadFromScrollBar(rows, GetVScrollBar()));
		Refresh();
	}

	// Conditions can change at any time, also by an undo.
	public override void _Process(double delta)
	{
		base._Process(delta);
		Refresh();
	}

	// Shows only the settings that match. An empty search matches everything.
	// False if nothing is left.
	public bool Filter(string search)
	{
		_search = search;
		return Refresh();
	}

	// Shows the settings that match the search and whose condition holds, and the
	// titles and lines belonging to them.
	private bool Refresh()
	{
		bool anyAbove = false;
		foreach (Group group in _groups)
		{
			bool any = false;
			foreach ((WidgetProperty property, Control slot) in group.Settings)
			{
				slot.Visible = property.Shown?.Invoke() != false
					&& SettingSearch.Matches(_search, group.Title, property.Label);
				any |= slot.Visible;
			}

			if (group.TitleSlot is not null)
				group.TitleSlot.Visible = any;
			// Only between two groups that are shown.
			if (group.Separator is not null)
				group.Separator.Visible = any && anyAbove;

			anyAbove |= any;
		}

		return anyAbove;
	}

	// A faded title if it has one, then each setting with its name above its controls.
	private static Group AddGroup(VBoxContainer rows, ConfigGroup group, HSeparator separator,
		Action<TextArea> onTextArea)
	{
		PopInSlot titleSlot = null;
		if (group.Title is not null)
		{
			var title = new Label { Text = group.Title, ThemeTypeVariation = "GroupTitle" };
			rows.AddChild(titleSlot = new PopInSlot(title));
		}

		var settings = new List<(WidgetProperty, Control)>();

		// Without any reset button, the number boxes start at the left edge.
		bool resetSpace = group.Properties.Any(property => property is NumberProperty { Reset: not null });
		foreach (WidgetProperty property in group.Properties)
		{
			Control setting = PropertyRow.Create(property, resetSpace);
			// The controls come last. Asked before the slot adds a node of its own.
			if (setting.GetChild(-1) is TextArea area)
				onTextArea(area);

			var slot = new PopInSlot(setting);
			rows.AddChild(slot);
			settings.Add((property, slot));
		}

		return new Group(group.Title, separator, titleSlot, settings);
	}

	// Keeps the rows clear of the scrollbar, only while there is one.
	private static MarginContainer PadFromScrollBar(Control rows, ScrollBar bar)
	{
		var padded = new MarginContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
		padded.AddChild(rows);

		void Apply() => padded.AddThemeConstantOverride("margin_right", bar.Visible ? Padding : 0);
		bar.VisibilityChanged += Apply;
		Apply();
		return padded;
	}

	// A group's controls. The separator above it and its title can be null.
	private record Group(string Title, Control Separator, Control TitleSlot,
		List<(WidgetProperty Property, Control Slot)> Settings);
}
