using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

// A list of the installed fonts, with a box to search them, as the content of a
// linked window. The rows are made a few per frame, so opening doesn't stall. A name
// is shown in its own font, with a checkmark, once hovered. The picked font's row is
// switched on, as a ToggleButton. Choosing one only gives its file's path to the caller.
public partial class SystemFontPicker : VBoxContainer
{
	private const float ListHeight = 360;
	// The time per frame for making rows, in microseconds.
	private const ulong FrameBudget = 4000;
	// All of them, once a list has been through the whole lot.
	private static (string Name, string Path)[] _fonts;

	private readonly LineEdit _search = new()
	{
		PlaceholderText = "Search",
		ClearButtonEnabled = true,
	};
	private readonly VBoxContainer _list = new() { SizeFlagsHorizontal = SizeFlags.ExpandFill };
	// Below the rows there are so far.
	private readonly Label _loading = new()
	{
		Text = "Loading...",
		HorizontalAlignment = HorizontalAlignment.Center,
	};
	private readonly List<FontRow> _rows = [];
	// The stored file's name of the font in use, empty for none.
	private readonly Func<string> _current;
	private readonly Action<string> _choose;
	// The fonts still to get a row, or null once all have one.
	private IEnumerator<(string Name, string Path)> _pending;
	// So that we are seen before the first, slowest, batch.
	private bool _drawn;
	// What is marked now, or null before the first time.
	private string _marked;

	// Godot needs a constructor without parameters.
	public SystemFontPicker() { }

	public SystemFontPicker(Func<string> current, Action<string> choose)
	{
		_current = current;
		_choose = choose;
		_pending = (_fonts ?? Find()).GetEnumerator();

		var scroll = new SmoothScroll
		{
			CustomMinimumSize = new Vector2(0, ListHeight),
			HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
		};
		_list.AddChild(_loading);
		scroll.AddPadded(_list);
		AddChild(_search);
		AddChild(scroll);

		_search.TextChanged += _ =>
		{
			foreach (FontRow row in _rows)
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
		MarkCurrent();

		if (_drawn && _pending is not null)
			AddRows();

		_drawn = true;
	}

	// The focus alone doesn't start the typing.
	private void StartTyping()
	{
		_search.GrabFocus();
		_search.Edit();
	}

	// Follows the font in use, such as after an undo or a drop.
	private void MarkCurrent()
	{
		string current = _current();
		if (current == _marked)
			return;

		_marked = current;
		foreach (FontRow row in _rows)
			row.ShowState(IsStoredCopy(current, row.Path));
	}

	// As many as fit in this frame's time.
	private void AddRows()
	{
		ulong start = Time.GetTicksUsec();
		while (Time.GetTicksUsec() - start < FrameBudget)
		{
			if (!_pending.MoveNext())
			{
				_pending = null;
				_loading.Visible = false;
				return;
			}

			AddRow(_pending.Current.Name, _pending.Current.Path);
		}
	}

	private void AddRow(string name, string path)
	{
		var row = new FontRow(name, path, () =>
		{
			_choose(path);
			// The click switched the row by itself: show what is really in use,
			// as the font may be the same one or unreadable.
			_marked = null;
		});
		row.Visible = Matches(row);
		_rows.Add(row);
		_list.AddChild(row);
		_list.MoveChild(_loading, -1);

		if (IsStoredCopy(_marked, path))
			row.ShowState(true);
	}

	private bool Matches(FontRow row)
	{
		return row.FontName.Contains(_search.Text.Trim(), StringComparison.OrdinalIgnoreCase);
	}

	// Whether the stored file is a copy of that one. FileStore keeps the name, at
	// most with a number added, so only then are the contents compared.
	private static bool IsStoredCopy(string stored, string path)
	{
		return stored != ""
			&& stored.GetExtension() == path.GetExtension()
			&& stored.GetBaseName().StartsWith(path.GetFile().GetBaseName())
			&& FileAccess.GetMd5(Fonts.Folder + stored) == FileAccess.GetMd5(path);
	}

	// One at a time, as asking for each file's path is slow. Fonts in a file we can't
	// load, such as a .ttc collection, are left out.
	private static IEnumerable<(string Name, string Path)> Find()
	{
		var found = new List<(string, string)>();
		foreach (string name in OS.GetSystemFonts().Distinct()
			.OrderBy(name => name, StringComparer.OrdinalIgnoreCase))
		{
			string path = OS.GetSystemFontPath(name);
			if (!Fonts.Extensions.Contains(path.GetExtension().ToLowerInvariant()))
				continue;

			found.Add((name, path));
			yield return (name, path);
		}

		_fonts = found.ToArray();
	}
}
