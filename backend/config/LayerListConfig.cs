using Godot;

// The [layer_list] section of the config file: the widget list window.
public class LayerListConfig
{
	// Whether it is there in edit mode.
	public bool Open { get; set; } = true;

	// Where it was dragged to, or null for the top right.
	public Vector2? Position { get; set; }

	// What it was resized to, or null to be as high as its rows need.
	public Vector2? Size { get; set; }
}
