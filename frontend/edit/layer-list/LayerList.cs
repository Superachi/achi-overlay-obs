using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

// The window listing all widgets in edit mode, the one drawn on top first. Selects,
// hides and reorders them. See GitHub issue #22.
public partial class LayerList : FloatingPanel
{
	// As wide as this, and as high as its rows need, but never smaller.
	private static readonly Vector2 Smallest = new(220, 100);
	// Frames until a new row has its place, so we can scroll to it.
	private const int LayoutFrames = 2;

	// Back to front, as they are drawn.
	private readonly Func<IEnumerable<OverlayWidget>> _widgets;
	private readonly Selection _selection;
	private readonly EditHistory _history;
	private readonly Action<OverlayWidget, Vector2> _openMenu;
	private readonly VBoxContainer _list = new() { SizeFlagsHorizontal = SizeFlags.ExpandFill };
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
		EditHistory history, Action<OverlayWidget, Vector2> openMenu, Func<bool> stillWanted,
		Func<Rect2> freeArea)
		: base("Widgets", stillWanted, freeArea)
	{
		_widgets = widgets;
		_selection = selection;
		_history = history;
		_openMenu = openMenu;
		// Its colour's alpha is how strongly the glass is tinted.
		ThemeTypeVariation = "FrostedPanel";
		CustomMinimumSize = Smallest;

		Rows.AddChild(new HSeparator());
		_scroll.AddPadded(_list);
		Rows.AddChild(_scroll);
		// Last, so it is over the rest.
		AddChild(new LayerDropArea(_scroll, _list, Drop));
	}

	// Where it was last dragged to, or null for the top right.
	public Vector2? OpensAt { get; set; }

	// Raised after it was dragged, with where it is now.
	public event Action<Vector2> Moved;

	public override void _Ready()
	{
		base._Ready();
		Frost.Apply(this);
	}

	public override void _Process(double delta)
	{
		FollowWidgets();
		FollowSelection();
		// Every frame, as heights are only known after layout.
		FitHeight(_scroll, Smallest);
		base._Process(delta);
	}

	public override void _GuiInput(InputEvent @event)
	{
		base._GuiInput(@event);

		// What its rows leave reaches us, such as the end of a drag by the title bar.
		if (@event is InputEventMouseButton { ButtonIndex: MouseButton.Left, Pressed: false })
			Moved?.Invoke(Position);
	}

	protected override void Place()
	{
		Rect2 free = FreeArea();
		Position = OpensAt ?? new Vector2(free.End.X - Smallest.X - Padding, free.Position.Y + Padding);
		KeepInFreeArea();
		PivotOffset = new Vector2(Smallest.X / 2, 0);
	}

	// Keeps a row for every widget, in order, topmost first.
	private void FollowWidgets()
	{
		OverlayWidget[] shown = _widgets().Reverse().ToArray();
		foreach (OverlayWidget gone in _byWidget.Keys.Except(shown).ToArray())
		{
			_list.RemoveChild(_byWidget[gone]);
			_byWidget[gone].QueueFree();
			_byWidget.Remove(gone);
		}

		for (int i = 0; i < shown.Length; i++)
		{
			if (!_byWidget.TryGetValue(shown[i], out LayerRow row))
			{
				row = new LayerRow(shown[i], Select, ToggleHidden, _openMenu);
				_byWidget[shown[i]] = row;
				_list.AddChild(row);
				// A new widget may have been selected before it had a row.
				if (shown[i] == _selected)
					_reveal = LayoutFrames;
			}

			if (row.GetIndex() != i)
				_list.MoveChild(row, i);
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
