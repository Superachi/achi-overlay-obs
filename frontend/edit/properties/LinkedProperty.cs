// A button among a widget's properties that opens a linked window, only in the config
// menu. For settings too many to list there. The label is the button's text, which
// is also what a search finds: it doesn't look inside the window.
public record LinkedProperty(string Label, LinkedWindow Window) : WidgetProperty(Label);
