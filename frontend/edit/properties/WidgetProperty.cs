// One row in a widget's Properties panel.
public abstract record WidgetProperty(string Label)
{
	// For a setting that depends on another: the row is only there while this is
	// true. Null for always.
	public System.Func<bool> Shown { get; init; }

	// What the setting does, in a sentence or two of plain language. Shown when the
	// mouse rests on its name, which then gets a dot. Null for none.
	public string Tooltip { get; init; }
}
