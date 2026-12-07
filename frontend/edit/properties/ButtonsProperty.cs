// Buttons side by side, such as quick picks for the setting above them. The row has no
// name of its own; Label only says what it is for.
public record ButtonsProperty(string Label, ButtonProperty[] Buttons) : WidgetProperty(Label);
