using System;

// The icon + label widget's config menu.
public partial class IconLabelWidget
{
	public override ConfigTab[] ConfigTabs(WidgetActions actions)
	{
		return [
			new ConfigTab("Content", [
				new ConfigGroup(null, [
					new TextProperty("Text", () => Text,
						text => actions.SetSetting(this, this, PropertyName.Text, text), Multiline: true)
					{
						Tooltip = "The text next to the icon. Press Enter for more lines.",
					},
				]),
				new ConfigGroup("Icon", IconRows(actions)),
			], "The icon and the text"),
			new ConfigTab("Text", [
				new ConfigGroup(null, TextStyleRows.Create(Style, (property, value, scrolled) =>
					actions.SetSetting(this, Style, property, value, scrolled))),
			], "How the text looks"),
			new ConfigTab("Widget", [new ConfigGroup(null, Properties(actions))], "The widget itself"),
		];
	}

	private WidgetProperty[] IconRows(WidgetActions actions)
	{
		Func<bool> shown = () => ShowIcon;

		return [
			new ToggleProperty("Show icon", () => ShowIcon,
				on => actions.SetSetting(this, this, PropertyName.ShowIcon, on), true)
			{
				Tooltip = "Turn off for a plain label. The icon is kept.",
			},
			new ImageFileProperty("Icon", () => IconFile,
				file => actions.SetSetting(this, this, PropertyName.IconFile, file))
			{
				Tooltip = "The picture (PNG, JPG, GIF, ICO or SVG). A GIF animates.",
				Shown = shown,
			},
			new NumberProperty("Icon size", MinIconSize, MaxIconSize, 1, () => IconSize,
				(value, scrolled) => actions.SetSetting(this, this, PropertyName.IconSize, (int)value, scrolled),
				Reset: DefaultIconSize, Preview: value => IconSize = (int)value)
			{
				Tooltip = "How big the icon is, in pixels along its longest side.",
				Shown = shown,
			},
			new ChoiceProperty("Icon position", Enum.GetNames<IconSide>(), () => IconPosition,
				side => actions.SetSetting(this, this, PropertyName.IconPosition, side),
				Reset: (int)IconSide.Left)
			{
				Tooltip = "Where the icon is, compared to the text.",
				Shown = shown,
			},
			new NumberProperty("Spacing", 0, MaxSpacing, 1, () => Spacing,
				(value, scrolled) => actions.SetSetting(this, this, PropertyName.Spacing, (int)value, scrolled),
				Reset: DefaultSpacing, Preview: value => Spacing = (int)value)
			{
				Tooltip = "The space between the icon and the text, in pixels.",
				Shown = shown,
			},
		];
	}
}
