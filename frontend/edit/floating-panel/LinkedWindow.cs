using System;
using Godot;

// What a LinkedButton opens: the window's title, and a maker of its content, which
// is asked each time the window is opened.
public record LinkedWindow(string Title, Func<Control> Content);
