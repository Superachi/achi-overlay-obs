// One tab of a widget's config menu: its name, its groups and an optional tooltip.
public record ConfigTab(string Name, ConfigGroup[] Groups, string Tooltip = null);

// Settings that belong together, under a title.
public record ConfigGroup(string Title, WidgetProperty[] Properties);
