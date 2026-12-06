// One page of a widget's config menu: its name, its groups and an optional tooltip.
// A menu with only one shows no tab button for it. Showing, if given, is told when the
// tab comes on (true) and when it goes off (false), also when the menu closes.
public record ConfigTab(string Name, ConfigGroup[] Groups, string Tooltip = null,
	System.Action<bool> Showing = null);

// Settings that belong together, under a title, or null for none.
public record ConfigGroup(string Title, WidgetProperty[] Properties);
