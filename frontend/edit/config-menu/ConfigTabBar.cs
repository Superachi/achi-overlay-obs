using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

// A row of buttons as in the top bar, a line, and below it the page of the button
// that is on. A search hides the buttons of pages without matches.
public class ConfigTabBar
{
	private readonly HBoxContainer _buttons = new();
	private readonly HSeparator _line = new();
	private readonly List<(ToggleButton Button, ConfigPage Page)> _tabs = [];

	// Adds all of it to rows. Each text area is handed to onTextArea.
	public ConfigTabBar(VBoxContainer rows, ConfigTab[] tabs, int gap, Action<TextArea> onTextArea)
	{
		_buttons.AddThemeConstantOverride("separation", gap);
		rows.AddChild(_buttons);
		rows.AddChild(_line);

		// Only one of the group can be on.
		var group = new ButtonGroup();
		foreach (ConfigTab tab in tabs)
		{
			var page = new ConfigPage(tab, onTextArea);
			var button = new ToggleButton(new MenuEntry(tab.Name, Tooltip: tab.Tooltip),
				on => page.Visible = on, hasDot: false)
			{ Group = group };

			_buttons.AddChild(button);
			rows.AddChild(page);
			_tabs.Add((button, page));
		}

		_tabs[0].Button.SwitchOn();
	}

	// Keeps the open tab if it has matches, or else opens the first that does.
	// False if none does, which hides the buttons and all pages.
	public bool Filter(string search)
	{
		foreach ((ToggleButton button, ConfigPage page) in _tabs)
		{
			button.Visible = page.Filter(search);
			// Back to the top, as what was in view may be gone.
			page.ScrollVertical = 0;
		}

		bool any = _tabs.Any(tab => tab.Button.Visible);
		_buttons.Visible = any;
		_line.Visible = any;

		(ToggleButton Button, ConfigPage Page) open = _tabs.First(tab => tab.Button.IsOn);
		if (any && !open.Button.Visible)
		{
			open = _tabs.First(tab => tab.Button.Visible);
			open.Button.SwitchOn();
		}

		// It was hidden if there were no matches before.
		open.Page.Visible = any;
		return any;
	}
}
