using System;
using Godot;

// The settings of one TextStyle, in a widget's menu. set is told how to make a change
// that counts: a property, its value, and whether it is part of a run of scrolling.
// For a widget with several styles, give each a prefix for the labels ("Title"
// gives "Title size").
public static class TextStyleRows
{
	public static WidgetProperty[] Create(TextStyle style,
		Action<StringName, Variant, bool> set, string prefix = "")
	{
		// "Size" alone, or "Title size" next to other styles.
		string Name(string label) => prefix == "" ? label : $"{prefix} {label.ToLowerInvariant()}";
		string of = prefix == "" ? "" : $"{prefix.ToLowerInvariant()} ";

		return [
			new FontFileProperty(Name("Font"), style.Font,
				file => set(TextStyle.PropertyName.FontName, file, false))
			{
				Tooltip = $"The font of the {of}text (TTF, OTF, WOFF or WOFF2). Drop it here, " +
					"browse for it or pick an installed one. Reset gives the default font.",
			},
			new NumberProperty(Name("Size"), TextStyle.MinSize, TextStyle.MaxSize, 1, () => style.Size,
				(value, scrolled) => set(TextStyle.PropertyName.Size, (int)value, scrolled),
				Reset: TextStyle.DefaultSize, Preview: value => style.Size = (int)value)
			{
				Tooltip = $"How big the {of}letters are.",
			},
			Colour(Name("Colour"), $"The colour of the {of}text.", style, set,
				TextStyle.PropertyName.Colour, Colors.White),
			new NumberProperty(Name("Transparency"), 0, 1, 0.01, () => style.Transparency,
				(value, scrolled) => set(TextStyle.PropertyName.Transparency, value, scrolled),
				Reset: 0, Preview: value => style.Transparency = (float)value)
			{
				Tooltip = $"How see-through the {of}text is. 0 is solid, 1 is invisible.",
			},
			Toggle(Name("Bold"), $"Makes the {of}text thicker.", style, set,
				TextStyle.PropertyName.Bold),
			Toggle(Name("Italic"), $"Slants the {of}text.", style, set,
				TextStyle.PropertyName.Italic),
			Toggle(Name("Underline"), $"Draws a line under the {of}text.", style, set,
				TextStyle.PropertyName.Underline),
			Toggle(Name("Strikethrough"), $"Draws a line through the {of}text.", style, set,
				TextStyle.PropertyName.Strikethrough),
			Toggle(Name("Outline"), $"Draws an edge around the letters of the {of}text.", style, set,
				TextStyle.PropertyName.Outline),
			Colour(Name("Outline colour"), "The colour of the edge.", style, set,
				TextStyle.PropertyName.OutlineColour, Colors.Black, () => style.Outline),
			new NumberProperty(Name("Outline thickness"), TextStyle.MinOutline, TextStyle.MaxOutline, 1,
				() => style.OutlineThickness,
				(value, scrolled) => set(TextStyle.PropertyName.OutlineThickness, (int)value, scrolled),
				Reset: TextStyle.DefaultOutline, Preview: value => style.OutlineThickness = (int)value)
			{
				Tooltip = "How thick the edge is.",
				Shown = () => style.Outline,
			},
		];
	}

	private static ToggleProperty Toggle(string label, string tooltip, TextStyle style,
		Action<StringName, Variant, bool> set, StringName property)
	{
		return new ToggleProperty(label, () => style.Get(property).AsBool(),
			value => set(property, value, false), Reset: false)
		{
			Tooltip = tooltip,
		};
	}

	private static ColorProperty Colour(string label, string tooltip, TextStyle style,
		Action<StringName, Variant, bool> set, StringName property, Color reset,
		Func<bool> shown = null)
	{
		return new ColorProperty(label, () => style.Get(property).AsColor(),
			value => set(property, value, false), value => style.Set(property, value), reset)
		{
			Tooltip = tooltip,
			Shown = shown,
		};
	}
}
