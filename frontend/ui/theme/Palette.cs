using Godot;

// The colours used in more than one place, defined once. A theme file can't refer
// to constants, so Apply puts them into the theme when the game starts.
public static class Palette
{
	// The purple of hover, selection and focus: #9146FF.
	public static readonly Color Accent = new(0.569f, 0.275f, 1);
	// The purple of what is pressed.
	public static readonly Color AccentDark = new(0.43f, 0.2f, 0.76f);
	// The red of actions that take the overlay off the stream, on hover and pressed.
	public static readonly Color Danger = new(0.698f, 0.18f, 0.19f);
	public static readonly Color DangerDark = new(0.541f, 0.13f, 0.14f);

	// The icons of notifications, by level.
	public static readonly Color Info = new(0.36f, 0.62f, 1);
	public static readonly Color Warning = new(1, 0.74f, 0.22f);
	public static readonly Color Problem = new(0.92f, 0.3f, 0.3f);

	// The see-through grey around widgets in edit mode, with Show bounds on.
	public static readonly Color Bounds = new(0.6f, 0.6f, 0.6f, 0.5f);
	// Guide lines drawn over a widget, such as where a 9-slice is cut.
	public static readonly Color Guide = new(1, 0.2f, 0.2f);

	public static void Apply(Theme theme)
	{
		Fill(theme, "Button", "hover", Accent);
		Fill(theme, "Button", "pressed", AccentDark);
		Fill(theme, "ColorPickerButton", "hover", Accent);
		Fill(theme, "ColorPickerButton", "pressed", AccentDark);
		Fill(theme, "DangerButton", "hover", Danger);
		Fill(theme, "DangerButton", "pressed", DangerDark);
		Fill(theme, "ToggleButton", "hover", Accent);
		Fill(theme, "RadioButton", "hover", Accent);
		Fill(theme, "PopupMenu", "hover", Accent);
		Fill(theme, "HSlider", "grabber_area_highlight", Accent);
		// Its pressed style is the same one.
		Fill(theme, "VScrollBar", "grabber_highlight", Accent);
		Fill(theme, "PopupListRow", "hover", Accent);
		Fill(theme, "PopupListDangerRow", "hover", Danger);
		Fill(theme, "SelectionHandle", "panel", Accent);
		Fill(theme, "SelectionTag", "normal", Accent);
		Outline(theme, "LineEdit", "focus", Accent);
	}

	// Styles shared between entries in the theme only need naming once.
	private static void Fill(Theme theme, string type, string name, Color color)
	{
		((StyleBoxFlat)theme.GetStylebox(name, type)).BgColor = color;
	}

	private static void Outline(Theme theme, string type, string name, Color color)
	{
		((StyleBoxFlat)theme.GetStylebox(name, type)).BorderColor = color;
	}
}
