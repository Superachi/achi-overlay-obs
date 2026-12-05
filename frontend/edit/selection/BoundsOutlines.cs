using System;
using System.Collections.Generic;
using Godot;

// A see-through grey line around every widget, to find those with nothing to show.
// Fills the screen, under the selection. See GitHub issue #4.
public partial class BoundsOutlines : Control
{
	// As wide as the selection's outline.
	private const float Width = 2;

	private readonly Func<IEnumerable<OverlayWidget>> _widgets;

	// Godot needs a constructor without parameters.
	public BoundsOutlines() : this(() => []) { }

	public BoundsOutlines(Func<IEnumerable<OverlayWidget>> widgets)
	{
		_widgets = widgets;
	}

	public override void _Ready()
	{
		// Clicks go through to what is behind us.
		MouseFilter = MouseFilterEnum.Ignore;
		SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
	}

	// Every frame, as widgets move, resize, come and go.
	public override void _Process(double delta)
	{
		if (IsVisibleInTree())
			QueueRedraw();
	}

	public override void _Draw()
	{
		// An unfilled rect is centred on its edge, so shrunk to stay inside.
		foreach (OverlayWidget widget in _widgets())
			DrawRect(widget.Bounds.Grow(-Width / 2), Palette.Bounds, false, Width);
	}
}
