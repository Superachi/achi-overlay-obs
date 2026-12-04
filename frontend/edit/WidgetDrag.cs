using Godot;

// One drag on a widget, from press to release. It becomes one change in the history.
public abstract class WidgetDrag
{
	// How much of a changed widget has to stay on the screen, and its smallest side.
	protected const float MinVisible = 20;

	protected OverlayWidget Widget { get; }

	protected WidgetDrag(OverlayWidget widget)
	{
		Widget = widget;
	}

	// Called as the mouse moves.
	public abstract void Update(Vector2 mouse);

	// Called on release.
	public abstract void Finish(EditHistory history);
}
