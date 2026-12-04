using System;
using Godot;

// A reset button, then Godot's checkbox with our toggle button's animations: it reads
// "On" and pulses purple while on, and reads "Off" and is grey while off.
public partial class ToggleField : HBoxContainer
{
	// The same for both texts, so a click doesn't change the width.
	private const float BoxWidth = 72;

	// Godot needs a constructor without parameters.
	public ToggleField() { }

	public ToggleField(Func<bool> get, Action<bool> set, bool reset)
	{
		FieldStart.AddTo(this, () => set(reset), $"Reset to {Text(reset)}");
		AddChild(new Switch(get, set) { CustomMinimumSize = new Vector2(BoxWidth, 0) });
	}

	private static string Text(bool on) => on ? "On" : "Off";

	private partial class Switch : ToggleButton
	{
		private readonly Func<bool> _get;

		// Godot needs a constructor without parameters.
		public Switch() { }

		public Switch(Func<bool> get, Action<bool> set)
			: base(new MenuEntry(Text(get())), set, hasDot: false,
				button: new CheckBox { FocusMode = FocusModeEnum.None })
		{
			_get = get;
			Reflect();
		}

		// Follows changes made elsewhere, such as an undo.
		public override void _Process(double delta)
		{
			base._Process(delta);
			Reflect();
		}

		// This calls set with the value there already is, which changes nothing.
		private void Reflect()
		{
			bool on = _get();
			Button.ButtonPressed = on;
			Button.Text = Text(on);
		}
	}
}
