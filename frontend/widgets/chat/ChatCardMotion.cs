using Godot;

// Brings in the card it is a child of: grows it from nothing, slides it from a side and
// fades it in, each at its own speed. Uses the settings as they were for this message.
public partial class ChatCardMotion : Node
{
	// A control with a scale of exactly 0 has no way back from the screen to itself.
	private const float SmallestScale = 0.001f;

	// Each goes from its start to rest. Null for a part that is off.
	private readonly SmoothValue _scale;
	private readonly SmoothValue _alpha;
	private readonly SmoothValue _distance;
	private readonly Vector2 _from;

	// Godot needs a constructor without parameters.
	public ChatCardMotion() { }

	public ChatCardMotion(ChatStyle style)
	{
		_scale = Part(style.EnterGrow, 0, 1);
		_alpha = Part(style.EnterFade, 0, 1);

		_from = (SlideSide)style.EnterSlideFrom switch
		{
			SlideSide.Left => Vector2.Left,
			SlideSide.Right => Vector2.Right,
			SlideSide.Top => Vector2.Up,
			SlideSide.Bottom => Vector2.Down,
			_ => Vector2.Zero,
		};
		if (_from != Vector2.Zero)
			_distance = Part(style.EnterSlideSpeed, style.EnterSlideDistance, 0);
	}

	// At once, so the card never shows at rest first.
	public override void _Ready()
	{
		Apply(0);
	}

	public override void _Process(double delta)
	{
		Apply(delta);
	}

	private static SmoothValue Part(float speed, float start, float end)
	{
		return speed > 0 ? new SmoothValue(speed, start) { Target = end } : null;
	}

	// The entry only sets the card's size, so the rest is ours.
	private void Apply(double delta)
	{
		var card = GetParent<Control>();

		// Grows from the middle.
		card.PivotOffset = card.Size / 2;
		float scale = _scale?.Update(delta) ?? 1;
		card.Scale = Vector2.One * Mathf.Max(scale, SmallestScale);
		card.Position = _from * (_distance?.Update(delta) ?? 0);

		float alpha = _alpha?.Update(delta) ?? 1;
		card.Modulate = new Color(1, 1, 1, alpha);

		// Nothing left to do once everything is at rest.
		if (IsAtRest(_scale) && IsAtRest(_alpha) && IsAtRest(_distance))
			SetProcess(false);
	}

	private static bool IsAtRest(SmoothValue part)
	{
		return part is null || part.Current == part.Target;
	}
}

// The side a card slides in from, in the order the settings list them.
public enum SlideSide { None, Left, Right, Top, Bottom }
