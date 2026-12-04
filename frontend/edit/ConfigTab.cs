// One page of a widget's config menu: its name, its groups and an optional tooltip.
// A menu with only one shows no tab button for it.
public record ConfigTab(string Name, ConfigGroup[] Groups, string Tooltip = null);

// Settings that belong together, under a title, or null for none.
public record ConfigGroup(string Title, WidgetProperty[] Properties);
