using System;
using Godot;

// The "Align to edge" submenu: a line for each side and corner of the screen.
public static class AlignMenu
{
	// The label and the direction: -1 is left or up, 1 is right or down, 0 stays put.
	private static readonly (string Label, Vector2I Direction)[] Edges = [
		("Top", Vector2I.Up),
		("Bottom", Vector2I.Down),
		("Left", Vector2I.Left),
		("Right", Vector2I.Right),
		("Top left", new Vector2I(-1, -1)),
		("Top right", new Vector2I(1, -1)),
		("Bottom left", new Vector2I(-1, 1)),
		("Bottom right", new Vector2I(1, 1)),
	];

	// align is called with the direction of the edge or corner that was picked.
	public static MenuEntry Create(Action<Vector2I> align)
	{
		MenuEntry[] rows = Array.ConvertAll(Edges,
			edge => new MenuEntry(edge.Label, () => align(edge.Direction)));

		return new MenuEntry("Align to edge", Icon: Icons.Load("arrows-left-right-to-line"),
			Children: rows);
	}
}
