using Godot;

// What Transparent shows in front of the see-through window.
public enum PatternStyle { Grid, DiagonalLines }

// The [background] section of the config file. The values here are the defaults.
public class BackgroundConfig
{
	// Whether what is behind the overlay shows through.
	public bool Transparent { get; set; }
	// Whether the background is cleared while another program has focus.
	public bool ClearWhenUnfocused { get; set; }
	// Seconds without focus before fading out starts, and seconds each fade takes.
	public float FadeDelay { get; set; } = 0.5f;
	public float FadeOutTime { get; set; } = 0.5f;
	public float FadeInTime { get; set; } = 0.5f;
	public PatternStyle Pattern { get; set; }
	// The side of one square, or the width of one diagonal stripe.
	public int GridSize { get; set; } = 40;
	// 0 is solid, 1 is no grid.
	public float GridTransparency { get; set; } = 0.5f;
	public Color GridColor1 { get; set; } = new(0.7f, 0.7f, 0.7f);
	public Color GridColor2 { get; set; } = new(0.3f, 0.3f, 0.3f);
}
