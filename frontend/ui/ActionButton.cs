using Godot;
using System;

// A button with an action plugged into it.
public partial class ActionButton : Button
{
	// Godot needs a constructor without parameters.
	public ActionButton() { }

	public ActionButton(string text, Action action)
	{
		Text = text;
		Pressed += action;
	}
}
