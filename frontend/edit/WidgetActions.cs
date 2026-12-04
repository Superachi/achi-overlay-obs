using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

// What the options in a widget's menu do. Every change goes through the history.
public class WidgetActions
{
	// How far a copy is placed from its original.
	private const float CopyOffset = 30;

	private readonly EditHistory _history;
	// All widgets on the overlay, asked each time, as they can come and go.
	private readonly Func<IEnumerable<OverlayWidget>> _widgets;
	// Puts a new widget on the overlay and selects it.
	private readonly Action<OverlayWidget> _add;

	public WidgetActions(EditHistory history, Func<IEnumerable<OverlayWidget>> widgets,
		Action<OverlayWidget> add)
	{
		_history = history;
		_widgets = widgets;
		_add = add;
	}

	// The menu every widget gets, unless its class changes it.
	public MenuEntry[] Defaults(OverlayWidget widget)
	{
		return [DeleteEntry(widget), DuplicateEntry(widget), Transform(widget), Ordering(widget)];
	}

	public MenuEntry DeleteEntry(OverlayWidget widget)
	{
		return new MenuEntry("Delete", () => Delete(widget));
	}

	public void Delete(OverlayWidget widget)
	{
		_history.Delete(widget);
	}

	public MenuEntry DuplicateEntry(OverlayWidget widget)
	{
		return new MenuEntry("Duplicate", () => Duplicate(widget));
	}

	// A little down and right of the original, and on top of everything.
	public void Duplicate(OverlayWidget widget)
	{
		OverlayWidget copy = LayoutLoader.Copy(widget);
		copy.Position = widget.KeepOnScreen(widget.Position + Vector2.One * CopyOffset).Round();
		copy.ZIndex = Math.Min(_widgets().Max(other => other.ZIndex) + 1,
			(int)RenderingServer.CanvasItemZMax);

		_add(copy);
		_history.Duplicate(widget, copy);
	}

	public MenuEntry Transform(OverlayWidget widget)
	{
		List<MenuEntry> options = [
			new MenuEntry("Reset scale", () => ResetScale(widget)),
			new MenuEntry("Center on screen", () => Center(widget)),
			new MenuEntry("Flip horizontally", () => FlipHorizontally(widget)),
		];
		if (widget.CanFlipVertically)
			options.Add(new MenuEntry("Flip vertically", () => FlipVertically(widget)));

		return new MenuEntry("Transform", Children: options.ToArray());
	}

	public void FlipHorizontally(OverlayWidget widget)
	{
		_history.FlipHorizontally(widget);
	}

	public void FlipVertically(OverlayWidget widget)
	{
		_history.FlipVertically(widget);
	}

	public void ResetScale(OverlayWidget widget)
	{
		_history.ResetScale(widget);
	}

	// The middle of the widget goes to the middle of the screen.
	public void Center(OverlayWidget widget)
	{
		Vector2 middle = (widget.GetViewportRect().Size - widget.Bounds.Size) / 2;
		_history.Move(widget, widget.Position, widget.KeepOnScreen(middle).Round());
	}

	public MenuEntry Ordering(OverlayWidget widget)
	{
		return new MenuEntry("Ordering", Children: [
			new MenuEntry("Send to back", () => SendToBack(widget)),
			new MenuEntry("Send to front", () => SendToFront(widget)),
		]);
	}

	// One layer below the lowest other widget, unless it is below all already.
	public void SendToBack(OverlayWidget widget)
	{
		int[] others = OtherLayers(widget);
		if (others.Length > 0 && widget.ZIndex >= others.Min())
			SetLayer(widget, others.Min() - 1);
	}

	// One layer above the highest other widget, unless it is above all already.
	public void SendToFront(OverlayWidget widget)
	{
		int[] others = OtherLayers(widget);
		if (others.Length > 0 && widget.ZIndex <= others.Max())
			SetLayer(widget, others.Max() + 1);
	}

	private int[] OtherLayers(OverlayWidget widget)
	{
		return _widgets().Where(other => other != widget).Select(other => other.ZIndex).ToArray();
	}

	private void SetLayer(OverlayWidget widget, int layer)
	{
		// The range Godot allows.
		layer = (int)Math.Clamp(layer, RenderingServer.CanvasItemZMin, RenderingServer.CanvasItemZMax);
		_history.Layer(widget, widget.ZIndex, layer);
	}
}
