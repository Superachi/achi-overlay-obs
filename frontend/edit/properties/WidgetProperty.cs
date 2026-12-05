// One row in a widget's Properties panel.
public abstract record WidgetProperty(string Label)
{
	// For a setting that depends on another: the row is only there while this is
	// true. Null for always.
	public System.Func<bool> Shown { get; init; }
}
