using Godot;

// The title of the selected widget, in a tag above the top left of its outline.
// A child of the SelectionBox, so it moves along and is hidden with it.
public partial class SelectionTag : Label
{
	public override void _Ready()
	{
		// Looks defined in theme.tres.
		ThemeTypeVariation = "SelectionTag";
		// Clicks go through to what is behind us.
		MouseFilter = MouseFilterEnum.Ignore;
	}

	// Takes where the box is on the screen. Without room above it, the tag goes
	// inside, and it stays on the screen past the top and left edges.
	public void ShowAt(string title, Vector2 box)
	{
		Text = title;
		// Also shrinks again after a longer title.
		Size = GetCombinedMinimumSize();

		float x = Mathf.Max(0, -box.X);
		float y = box.Y >= Size.Y ? -Size.Y : Mathf.Max(0, -box.Y);
		Position = new Vector2(x, y);
		// Pops from the corner it shares with the outline.
		PivotOffset = new Vector2(0, y < 0 ? Size.Y : 0);
	}
}
