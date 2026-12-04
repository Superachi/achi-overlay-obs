using System;
using Godot;

// A button that switches on and off, usable like a radio button. While on its text,
// icon, dot and outline are in the accent colour, gently pulsing; while off the dot
// is an empty ring. The dot is on the right, or on the left in a list of radio buttons.
// Without the dot it serves as a tab, or animates a button with a mark of its own.
// To allow only one of several to be on, give their Button the same ButtonGroup.
public partial class ToggleButton : ActionButton
{
	// Looks defined in theme.tres, with room on the right for the dot.
	private const string Style = "ToggleButton";
	// With that room on the left.
	private const string DotLeftStyle = "RadioButton";
	// The same without that room.
	private const string NoDotStyle = "TabButton";
	private readonly bool _hasDot = true;
	private readonly bool _dotLeft;
	private const float DotRadius = 5;
	// From the button's edge on the dot's side to the middle of the dot.
	private const float DotInset = 13;
	private const float PulseSeconds = 2;
	// How far towards white the accent gets at the top of a pulse.
	private const float PulseStrength = 0.4f;
	// What follows the pulse. The colours while off are left to the theme.
	private static readonly StringName[] PulsingColors =
		[
		"font_pressed_color", "font_hover_pressed_color", "icon_pressed_color", "icon_hover_pressed_color",
		// A CheckBox's own box.
		"checkbox_checked_color",
	];

	// Drawn over the button: the dot, and the outline while on.
	private readonly Control _marks = new() { MouseFilter = MouseFilterEnum.Ignore };
	private readonly SineWave _pulse = new(PulseSeconds);
	// Our own copy, as we change its colour.
	private StyleBoxFlat _outline;

	// Buttons sharing a group switch each other off.
	public ButtonGroup Group
	{
		set => Button.ButtonGroup = value;
	}

	public bool IsOn => Button.ButtonPressed;

	// Godot needs a constructor without parameters.
	public ToggleButton() { }

	// onToggled gets true when switched on, false when switched off.
	public ToggleButton(MenuEntry entry, Action<bool> onToggled, bool hasDot = true,
		bool dotLeft = false, Button button = null) : base(entry, button)
	{
		_hasDot = hasDot;
		_dotLeft = dotLeft;
		// A button of another kind keeps its own looks.
		if (button is null)
			Button.ThemeTypeVariation = hasDot ? (dotLeft ? DotLeftStyle : Style) : NoDotStyle;
		// The texts of a list line up beside their dots.
		if (dotLeft)
			Button.Alignment = HorizontalAlignment.Left;
		Button.ToggleMode = true;
		Button.AddChild(_marks);
		_marks.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
		_marks.Draw += DrawMarks;
		Button.Toggled += on =>
		{
			// Every time from the plain accent.
			_pulse.Restart();
			ShowPulse();
			onToggled(on);
		};
	}

	public override void _Ready()
	{
		base._Ready();
		_outline = (StyleBoxFlat)_marks.GetThemeStylebox("outline", Style).Duplicate();
		ShowPulse();
	}

	public override void _Process(double delta)
	{
		base._Process(delta);

		if (!Button.ButtonPressed)
			return;

		_pulse.Update(delta);
		ShowPulse();
	}

	// As if clicked, so onToggled is called too.
	public void SwitchOn()
	{
		Button.ButtonPressed = true;
	}

	// As if clicked off.
	public void SwitchOff()
	{
		Button.ButtonPressed = false;
	}

	private Color Accent()
	{
		return Palette.Accent.Lightened(_pulse.Current * PulseStrength);
	}

	private void ShowPulse()
	{
		if (!IsNodeReady())
			return;

		Color accent = Accent();
		foreach (StringName name in PulsingColors)
			Button.AddThemeColorOverride(name, accent);

		_marks.QueueRedraw();
	}

	private void DrawMarks()
	{
		bool on = Button.ButtonPressed;
		Color color = on ? Accent() : _marks.GetThemeColor("dot", Style);
		var middle = new Vector2(_dotLeft ? DotInset : _marks.Size.X - DotInset, _marks.Size.Y / 2);

		if (_hasDot)
			_marks.DrawArc(middle, DotRadius, 0, Mathf.Tau, 24, color, 1.5f, true);

		if (!on)
			return;

		if (_hasDot)
			_marks.DrawCircle(middle, DotRadius - 2.5f, color, antialiased: true);

		_outline.BorderColor = color;
		_marks.DrawStyleBox(_outline, new Rect2(Vector2.Zero, _marks.Size));
	}
}
