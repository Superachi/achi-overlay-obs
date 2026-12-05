using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

// The list of all widgets in edit mode, the one drawn on top first. Selects, hides and
// reorders them. See GitHub issue #22.
public partial class LayerList : PanelContainer
{
	private const float Width = 220;
	private const int Padding = 8;
	// Frames until a new row has its place, so we can scroll to it.
	private const int LayoutFrames = 2;

	// Back to front, as they are drawn.
	private readonly Func<IEnumerable<OverlayWidget>> _widgets;
	private readonly Selection _selection;
	private readonly EditHistory _history;
	private readonly Action<OverlayWidget, Vector2> _openMenu;
	private readonly VBoxContainer _rows = new();
	private readonly SmoothScroll _scroll = new()
	{
		SizeFlagsVertical = SizeFlags.ExpandFill,
		HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
	};
	private readonly Dictionary<OverlayWidget, LayerRow> _byWidget = [];
	private OverlayWidget _selected;
	// Counts down to scrolling to the selected row.
	private int _reveal;

	// Godot needs a constructor without parameters.
	public LayerList() { }

	public LayerList(Func<IEnumerable<OverlayWidget>> widgets, Selection selection,
		EditHistory history, Action<OverlayWidget, Vector2> openMenu)
	{
		_widgets = widgets;
		_selection = selection;
		_history = history;
		_openMenu = openMenu;
	}

	// The part of the screen that is left to others while we are shown.
	public Rect2 LeftOver(Rect2 free)
	{
		float taken = Width + Padding;
		return new Rect2(free.Position.X + (AtLeft ? taken : 0), free.Position.Y,
			free.Size.X - taken, free.Size.Y);
	}

	public override void _Ready()
	{
		// Its colour's alpha is how strongly the glass is tinted.
		ThemeTypeVariation = "FrostedPanel";
		Frost.Apply(this);

		var column = new VBoxContainer();
		column.AddChild(CreateHeader());
		column.AddChild(new HSeparator());
		column.AddChild(_scroll);
		_rows.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		_scroll.AddPadded(_rows);

		var margin = new MarginContainer();
		foreach (string side in new[] { "left", "top", "right", "bottom" })
			margin.AddThemeConstantOverride($"margin_{side}", Padding);
		margin.AddChild(column);
		AddChild(margin);
		// Last, so it is over the rest.
		AddChild(new LayerDropArea(_scroll, _rows, Drop));
		SetUpPlace();
	}

	public override void _Process(double delta)
	{
		FollowWidgets();
		FollowSelection();
		FollowEdge();
	}

	// Keeps a row for every widget, in order, topmost first.
	private void FollowWidgets()
	{
		OverlayWidget[] shown = _widgets().Reverse().ToArray();
		foreach (OverlayWidget gone in _byWidget.Keys.Except(shown).ToArray())
		{
			_rows.RemoveChild(_byWidget[gone]);
			_byWidget[gone].QueueFree();
			_byWidget.Remove(gone);
		}

		for (int i = 0; i < shown.Length; i++)
		{
			if (!_byWidget.TryGetValue(shown[i], out LayerRow row))
			{
				row = new LayerRow(shown[i], Select, ToggleHidden, _openMenu);
				_byWidget[shown[i]] = row;
				_rows.AddChild(row);
				// A new widget may have been selected before it had a row.
				if (shown[i] == _selected)
					_reveal = LayoutFrames;
			}

			if (row.GetIndex() != i)
				_rows.MoveChild(row, i);
		}
	}

	private void FollowSelection()
	{
		OverlayWidget target = _selection.Target;
		if (target != _selected)
		{
			_selected = target;
			_reveal = LayoutFrames;
		}

		foreach (LayerRow row in _byWidget.Values)
			row.Sync(row.Widget == target);

		if (_reveal > 0 && --_reveal == 0 && target is not null
			&& _byWidget.TryGetValue(target, out LayerRow selected))
			_scroll.EnsureControlVisible(selected);
	}

	private void Select(OverlayWidget widget)
	{
		_selection.Target = widget;
		Log.Info($"selected {WidgetTitle.Of(widget.Name)} in the widget list");
	}

	private void ToggleHidden(OverlayWidget widget)
	{
		_history.SetHidden(widget, !widget.IsHidden);
	}

	// slot is how many rows are above where it was dropped, itself included.
	private void Drop(OverlayWidget widget, int slot)
	{
		List<OverlayWidget> order = _widgets().Reverse().ToList();
		int from = order.IndexOf(widget);
		int to = from < slot ? slot - 1 : slot;
		if (from < 0 || to == from)
			return;

		order.RemoveAt(from);
		order.Insert(Math.Min(to, order.Count), widget);
		order.Reverse();
		_history.Reorder(order);
	}
}
