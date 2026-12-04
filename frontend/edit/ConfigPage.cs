using System;
using System.Linq;
using Godot;

// Builds one page of the config menu: its groups of settings, in a list that scrolls.
public static class ConfigPage
{
	private const int Padding = 8;
	// Between settings, which are two lines each.
	private const int SettingGap = 12;

	// Hidden at first. Each text area is handed to onTextArea.
	public static SmoothScroll Create(ConfigTab tab, Action<TextArea> onTextArea)
	{
		var rows = new VBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
		rows.AddThemeConstantOverride("separation", SettingGap);
		foreach (ConfigGroup group in tab.Groups)
		{
			if (group != tab.Groups[0])
				rows.AddChild(new HSeparator());

			AddGroup(rows, group, onTextArea);
		}

		var page = new SmoothScroll
		{
			Visible = false,
			SizeFlagsVertical = Control.SizeFlags.ExpandFill,
			HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
		};
		page.AddChild(PadFromScrollBar(rows, page.GetVScrollBar()));
		return page;
	}

	// A faded title if it has one, then each setting with its name above its controls.
	private static void AddGroup(VBoxContainer rows, ConfigGroup group, Action<TextArea> onTextArea)
	{
		if (group.Title is not null)
		{
			var title = new Label { Text = group.Title, ThemeTypeVariation = "GroupTitle" };
			rows.AddChild(new PopInSlot(title));
		}

		// Without any reset button, the number boxes start at the left edge.
		bool resetSpace = group.Properties.Any(property => property is NumberProperty { Reset: not null });
		foreach (WidgetProperty property in group.Properties)
		{
			Control setting = PropertyRow.Create(property, resetSpace);
			rows.AddChild(new PopInSlot(setting));

			// The controls come last.
			if (setting.GetChild(-1) is TextArea area)
				onTextArea(area);
		}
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
}
