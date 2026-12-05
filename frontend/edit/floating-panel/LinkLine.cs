using Godot;

// The dotted line between a linked panel and its owner, from the side of one to the
// side of the other that face each other. Its look is only here. It has to share
// their parent, before all panels, and removes itself with the linked panel.
public partial class LinkLine : Control
{
	private const float Thickness = 2;
	private const float Dash = 6;

	private readonly FloatingPanel _owner;
	private readonly LinkedPanel _linked;

	// Godot needs a constructor without parameters.
	public LinkLine() { }

	public LinkLine(FloatingPanel owner, LinkedPanel linked)
	{
		_owner = owner;
		_linked = linked;
		MouseFilter = MouseFilterEnum.Ignore;
	}

	public override void _Process(double delta)
	{
		if (!IsInstanceValid(_linked) || _linked.IsQueuedForDeletion())
			QueueFree();

		QueueRedraw();
	}

	public override void _Draw()
	{
		if (!IsShown(_owner) || !IsShown(_linked))
			return;

		Rect2 a = _owner.GetRect();
		Rect2 b = _linked.GetRect();
		// How far apart they are; negative where they share a column or a row.
		float apartX = Mathf.Max(b.Position.X - a.End.X, a.Position.X - b.End.X);
		float apartY = Mathf.Max(b.Position.Y - a.End.Y, a.Position.Y - b.End.Y);
		if (apartX <= 0 && apartY <= 0)
			return;

		Vector2 from = a.GetCenter();
		Vector2 to = b.GetCenter();
		if (apartX >= apartY)
		{
			bool right = to.X > from.X;
			from.X = right ? a.End.X : a.Position.X;
			to.X = right ? b.Position.X : b.End.X;
		}
		else
		{
			bool below = to.Y > from.Y;
			from.Y = below ? a.End.Y : a.Position.Y;
			to.Y = below ? b.Position.Y : b.End.Y;
		}

		// Fades with whichever is fading.
		float alpha = Mathf.Min(_owner.Modulate.A, _linked.Modulate.A);
		DrawDashedLine(from, to, new Color(Palette.Accent, alpha), Thickness, Dash);
	}

	private static bool IsShown(FloatingPanel panel)
	{
		return IsInstanceValid(panel) && panel.Visible;
	}
}
