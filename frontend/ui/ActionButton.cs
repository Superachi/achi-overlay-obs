using Godot;

// A button with an action plugged into it.
public partial class ActionButton : Button
{
	// Godot needs a constructor without parameters.
	public ActionButton() { }

	public ActionButton(MenuEntry entry)
	{
		Text = entry.Label;
		TooltipText = entry.Tooltip ?? "";
		Icon = entry.Icon;

		if (entry.OnPressed is not null)
			Pressed += entry.OnPressed;
	}
}
