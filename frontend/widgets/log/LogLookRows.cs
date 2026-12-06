using System;
using Godot;

// The settings of a LogLook, in the log widget's menu: which parts of a line show, and
// the colour of each level. set is told how to make a change that counts: a property and
// its value.
public static class LogLookRows
{
	public static ConfigGroup[] Create(LogLook look, Action<StringName, Variant> set)
	{
		var defaults = new LogLook();

		return [
			new ConfigGroup("Shown in front of the message", [
				Toggle(look, set, "Time", LogLook.PropertyName.ShowTime,
					"The time the line was logged, such as 14:02:11."),
				Toggle(look, set, "Level", LogLook.PropertyName.ShowLevel,
					"The level as three letters: DBG, INF, WRN or ERR."),
				Toggle(look, set, "Category", LogLook.PropertyName.ShowCategory,
					"The category of the line, such as Twitch or Layout."),
				Toggle(look, set, "File name", LogLook.PropertyName.ShowFile,
					"The name of the code file that logged the line."),
				Toggle(look, set, "Line number", LogLook.PropertyName.ShowLine,
					"The line in that code file. Shown on its own as [line 12]."),
			]),
			new ConfigGroup("Level colours", [
				Colour(look, set, "Debug colour", LogLook.PropertyName.DebugColour, defaults.DebugColour,
					"The colour of Debug lines."),
				Colour(look, set, "Info colour", LogLook.PropertyName.InfoColour, defaults.InfoColour,
					"The colour of Info lines, the normal ones."),
				Colour(look, set, "Warning colour", LogLook.PropertyName.WarningColour,
					defaults.WarningColour, "The colour of warnings."),
				Colour(look, set, "Error colour", LogLook.PropertyName.ErrorColour, defaults.ErrorColour,
					"The colour of errors."),
			]),
		];
	}

	private static ToggleProperty Toggle(LogLook look, Action<StringName, Variant> set, string label,
		StringName property, string tooltip)
	{
		return new ToggleProperty(label, () => look.Get(property).AsBool(),
			value => set(property, value), Reset: true)
		{
			Tooltip = tooltip + " Only the widget changes: the output and the log file keep it.",
		};
	}

	private static ColorProperty Colour(LogLook look, Action<StringName, Variant> set, string label,
		StringName property, Color reset, string tooltip)
	{
		return new ColorProperty(label, () => look.Get(property).AsColor(),
			value => set(property, value), value => look.Set(property, value), reset)
		{
			Tooltip = tooltip,
		};
	}
}
