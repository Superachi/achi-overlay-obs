using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

// A list of the open windows, with a box to search them, as the content of a linked
// window. It follows windows opening, closing and changing title while shown. Choosing
// one only gives it to the caller.
public partial class WindowPicker : VBoxContainer
{
	private const float ListWidth = 440;
	private const float ListHeight = 360;
	private const double RefreshSeconds = 1;

	private readonly LineEdit _search = new()
	{
		PlaceholderText = "Search",
		ClearButtonEnabled = true,
	};
	private readonly VBoxContainer _list = new() { SizeFlagsHorizontal = SizeFlags.ExpandFill };
	private readonly Dictionary<IntPtr, WindowRow> _rows = new();
	// The followed window's handle, zero for none.
	private readonly Func<IntPtr> _current;
	private readonly Action<WindowInfo> _choose;
	private double _wait;

	// Godot needs a constructor without parameters.
	public WindowPicker() { }

	public WindowPicker(Func<IntPtr> current, Action<WindowInfo> choose)
	{
		_current = current;
		_choose = choose;

		var scroll = new SmoothScroll
		{
			CustomMinimumSize = new Vector2(ListWidth, ListHeight),
			HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
		};
		scroll.AddPadded(_list);
		AddChild(_search);
		AddChild(scroll);

		_search.TextChanged += _ =>
		{
			foreach (WindowRow row in _rows.Values)
				row.Visible = Matches(row);

			scroll.ScrollVertical = 0;
		};
	}

	public override void _Ready()
	{
		// Later, as the window around us is not shown yet.
		Callable.From(StartTyping).CallDeferred();
	}

	public override void _Process(double delta)
	{
		_wait -= delta;
		if (_wait <= 0)
		{
			_wait = RefreshSeconds;
			Refresh();
		}

		// Follows the picked window, also after an undo.
		IntPtr current = _current();
		foreach ((IntPtr handle, WindowRow row) in _rows)
		{
			if (row.IsOn != (handle == current))
				row.ShowState(handle == current);
		}
	}

	// The focus alone doesn't start the typing.
	private void StartTyping()
	{
		_search.GrabFocus();
		_search.Edit();
	}

	// Rows are kept while their window is, so they don't pop in again on a new title.
	// Sorted by program, then handle, so a new title doesn't move them either.
	private void Refresh()
	{
		WindowInfo[] windows = WindowTitles.List()
			.OrderBy(window => window.Program, StringComparer.OrdinalIgnoreCase)
			.ThenBy(window => window.Handle)
			.ToArray();

		foreach (IntPtr gone in _rows.Keys.Except(windows.Select(window => window.Handle)).ToArray())
		{
			_rows[gone].QueueFree();
			_rows.Remove(gone);
		}

		for (int place = 0; place < windows.Length; place++)
		{
			WindowInfo window = windows[place];
			if (!_rows.TryGetValue(window.Handle, out WindowRow row))
			{
				row = new WindowRow(chosen => _choose(chosen));
				_rows[window.Handle] = row;
				_list.AddChild(row);
			}

			row.Present(window);
			row.Visible = Matches(row);
			_list.MoveChild(row, place);
		}
	}

	private bool Matches(WindowRow row)
	{
		return row.Line.Contains(_search.Text.Trim(), StringComparison.OrdinalIgnoreCase);
	}

	// One window's button: Program name: "Window caption".
	private partial class WindowRow : ToggleButton
	{
		private WindowInfo _window;

		public string Line { get; private set; } = "";

		// Godot needs a constructor without parameters.
		public WindowRow() { }

		public WindowRow(Action<WindowInfo> choose)
			: this(new Button
			{
				ThemeTypeVariation = "RadioButton",
				// A long title is cut off, so it never widens the window.
				ClipText = true,
				TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis,
			}, choose) { }

		private WindowRow(Button button, Action<WindowInfo> choose)
			: base(new MenuEntry(""), _ => { }, dotLeft: true, button: button)
		{
			// Also on the row that is on already, which then stays on.
			button.Pressed += () => choose(_window);
		}

		public void Present(WindowInfo window)
		{
			_window = window;
			string line = $"{window.Program}: \"{window.Title}\"";
			if (line == Line)
				return;

			Line = line;
			Text = line;
		}
	}
}
