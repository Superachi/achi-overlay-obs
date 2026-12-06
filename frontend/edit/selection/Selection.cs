using System.Linq;
using Godot;

// Which widget is selected. Each selection has a SelectionBox of its own, so an old
// one can still be animating out while the new one animates in.
public partial class Selection : Control
{
	private SelectionBox _current;

	// The selected widget, or null for none.
	public OverlayWidget Target
	{
		get => _current is { IsEnding: false } ? _current.Target : null;
		set
		{
			if (value == Target)
				return;

			Deselect();
			_current?.End();
			_current = null;
			if (value is null)
				return;

			value.IsSelected = true;

			// This widget may still have one on its way out.
			foreach (SelectionBox old in Boxes().Where(box => box.Target == value))
				old.QueueFree();

			_current = new SelectionBox(value);
			AddChild(_current);
		}
	}

	public override void _Ready()
	{
		// Clicks go through to what is behind us.
		MouseFilter = MouseFilterEnum.Ignore;
	}

	// Selects nothing, without animating.
	public void Clear()
	{
		Deselect();
		foreach (SelectionBox box in Boxes())
			box.QueueFree();

		_current = null;
	}

	private void Deselect()
	{
		if (Target is { } selected && IsInstanceValid(selected))
			selected.IsSelected = false;
	}

	public bool IsOnHandle(Vector2 point) => Target is not null && _current.IsOnHandle(point);

	// The side whose handle is at that point, or zero for none.
	public Vector2I EdgeAt(Vector2 point) => Target is null ? Vector2I.Zero : _current.EdgeAt(point);

	// A box frees itself when done, so we ask for them rather than keep a list.
	private SelectionBox[] Boxes()
	{
		return GetChildren().OfType<SelectionBox>().Where(box => !box.IsQueuedForDeletion()).ToArray();
	}
}
