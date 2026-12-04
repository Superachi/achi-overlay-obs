using Godot;

// How something appears and disappears. Disappearing is the same, backwards.
// A higher speed arrives sooner. FromScale is the size it grows from; 1 is no growing.
// SlideFrom is where it comes from, seen from where it ends up: direction and distance.
public record TransitionStyle(float Speed = 20, bool Fade = true, float FromScale = 1,
	Vector2 SlideFrom = default)
{
	// Shared, so elements that should match do match.
	public static readonly TransitionStyle Pop = new(FromScale: 0.8f);
	// Comes down from 60 px above.
	public static readonly TransitionStyle Drop = new(SlideFrom: new Vector2(0, -60));
	// Fade, grow from nothing.
	public static readonly TransitionStyle PopIn = new(FromScale: 0);
	// PopIn backwards, but quicker.
	public static readonly TransitionStyle PopOut = PopIn with { Speed = 35 };
	public static readonly TransitionStyle FadeOnly = new();
}
