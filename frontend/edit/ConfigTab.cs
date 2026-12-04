// One tab of a widget's config menu: its name, its rows and an optional tooltip.
public record ConfigTab(string Name, WidgetProperty[] Properties, string Tooltip = null);
