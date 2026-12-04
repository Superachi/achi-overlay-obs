// How something appears and disappears. Disappearing is the same, backwards.
// A higher speed arrives sooner. FromScale is the size it grows from; 1 is no growing.
public record TransitionStyle(float Speed = 20, bool Fade = true, float FromScale = 1)
{
	// Shared, so elements that should match do match.
	public static readonly TransitionStyle Pop = new(FromScale: 0.8f);
}
