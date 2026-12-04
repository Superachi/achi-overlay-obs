using System;

// A file among a widget's properties, only in the config menu, set by dropping it
// on the row. Get gives the stored file's name, empty for none. Import is given the
// dropped file's full path and may ignore one it can't use. Changing has to go
// through the edit history. Play, if given, gets a button of its own.
public record FileProperty(string Label, string[] Extensions, Func<string> Get,
	Action<string> Import, Action Reset, Action Play = null)
	: WidgetProperty(Label);
