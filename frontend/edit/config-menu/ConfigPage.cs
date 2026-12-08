using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

// One page of the config menu: its groups of settings, in a list that scrolls. The
// rows are built one at a time, by BuildNext.
public partial class ConfigPage : SmoothScroll
{
	// Between settings, which are two lines each.
	private const int SettingGap = 12;

	// What a search and the settings' conditions hide and show, per group.
	private readonly List<Group> _groups = [];
	private string _search = "";
	// The rows still to be built.
	private readonly IEnumerator<bool> _pending;

	// Godot needs a constructor without parameters.
	public ConfigPage() { }

	// Hidden and empty at first. Each text area is handed to onTextArea.
	public ConfigPage(ConfigTab tab, Action<TextArea> onTextArea)
	{
		Visible = false;
		SizeFlagsVertical = SizeFlags.ExpandFill;
		HorizontalScrollMode = ScrollMode.Disabled;

		var rows = new VBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
		rows.AddThemeConstantOverride("separation", SettingGap);
		AddPadded(rows);
		_pending = Build(rows, tab, onTextArea).GetEnumerator();
		VisibilityChanged += PauseWhileHidden;
	}

	public override void _Ready()
	{
		PauseWhileHidden();
	}

	// Conditions can change at any time, also by an undo.
	public override void _Process(double delta)
	{
		base._Process(delta);
		Refresh();
	}

	// Builds the next setting's row. False once there are none left.
	public bool BuildNext()
	{
		return _pending.MoveNext();
	}

	// Shows only the settings that match. An empty search matches everything.
	// False if nothing is left.
	public bool Filter(string search)
	{
		_search = search;
		return Refresh();
	}

	// A hidden page, and so every field on it, does nothing each frame. The fields
	// catch up on the first frame it is shown again.
	private void PauseWhileHidden()
	{
		ProcessMode = Visible ? ProcessModeEnum.Inherit : ProcessModeEnum.Disabled;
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

	// Per group a line between it and the one above, a faded title if it has one,
	// then each setting with its name above its controls. Yields after each setting.
	private IEnumerable<bool> Build(VBoxContainer rows, ConfigTab tab, Action<TextArea> onTextArea)
	{
		foreach (ConfigGroup group in tab.Groups)
		{
			HSeparator separator = null;
			if (group != tab.Groups[0])
				rows.AddChild(separator = new HSeparator());

			PopInSlot titleSlot = null;
			if (group.Title is not null)
			{
				var title = new Label { Text = group.Title, ThemeTypeVariation = "GroupTitle" };
				rows.AddChild(titleSlot = new PopInSlot(title));
			}

			var settings = new List<(WidgetProperty, Control)>();
			_groups.Add(new Group(group.Title, separator, titleSlot, settings));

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
				yield return true;
			}
		}

		// Before we are measured.
		Refresh();
	}

	// A group's controls. The separator above it and its title can be null.
	private record Group(string Title, Control Separator, Control TitleSlot,
		List<(WidgetProperty Property, Control Slot)> Settings);
}
