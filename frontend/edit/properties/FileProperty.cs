using System;
using Godot;

// A file among a widget's properties, only in the config menu, set by dropping it
// on its zone or browsing
// for it. Prompt is shown while there is none. Get gives the stored file's name, empty for none. Import is given the
// chosen file's full path and may ignore one it can't use. Changing has to go
// through the edit history. Play, Configure and PickInstalled, if given, get buttons of
// their own; PickInstalled is given a node to open its list from.
public record FileProperty(string Label, string[] Extensions, Func<string> Get,
	Action<string> Import, Action Reset, string Prompt, Action Play = null,
	Action Configure = null, Action<Node> PickInstalled = null)
	: WidgetProperty(Label);
