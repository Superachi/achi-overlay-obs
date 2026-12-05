using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

// A list of the installed fonts, with a box to search them, as the content of a
// linked window. A name is shown in its own font, with a checkmark, once hovered.
// The picked font's row is switched on, as a ToggleButton. Choosing one only gives
// its file's path to the caller.
public partial class SystemFontPicker : VBoxContainer
{
	private const float ListHeight = 360;
	// Every row keeps these, whatever its font and with or without the checkmark.
	private const float RowHeight = 36;
	private const int CheckWidth = 14;
	// Found the first time the list is opened: name and file of each usable font.
	private static (string Name, string Path)[] _fonts;

	private readonly LineEdit _search = new()
	{
		PlaceholderText = "Search",
		ClearButtonEnabled = true,
	};
	private readonly List<FontRow> _rows = [];
	// The stored file's name of the font in use, empty for none.
	private readonly Func<string> _current;
	// What is marked now, or null before the first time.
	private string _marked;

	// Godot needs a constructor without parameters.
	public SystemFontPicker() { }

	public SystemFontPicker(Func<string> current, Action<string> choose)
	{
		_current = current;
		_fonts ??= Find();

		var rows = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
		var scroll = new SmoothScroll
		{
			CustomMinimumSize = new Vector2(0, ListHeight),
			HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
		};
		scroll.AddPadded(rows);
		AddChild(_search);
		AddChild(scroll);

		foreach ((string name, string path) in _fonts)
		{
			var row = new FontRow(name, path, () =>
			{
				choose(path);
				// The click switched the row by itself: show what is really in use,
				// as the font may be the same one or unreadable.
				_marked = null;
			});
			_rows.Add(row);
			rows.AddChild(row);
		}

		_search.TextChanged += text =>
		{
			foreach (FontRow row in _rows)
				row.Visible = row.FontName.Contains(text.Trim(), StringComparison.OrdinalIgnoreCase);

			scroll.ScrollVertical = 0;
		};
	}

	public override void _Ready()
	{
		// Later, as the window around us is not shown yet.
		Callable.From(StartTyping).CallDeferred();
	}

	// Follows the font in use, such as after an undo or a drop.
	public override void _Process(double delta)
	{
		string current = _current();
		if (current == _marked)
			return;

		_marked = current;
		foreach (FontRow row in _rows)
			row.ShowState(IsStoredCopy(current, row.Path));
	}

	// The focus alone doesn't start the typing.
	private void StartTyping()
	{
		_search.GrabFocus();
		_search.Edit();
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

	// Fonts in a file we can't load, such as a .ttc collection, are left out.
	private static (string, string)[] Find()
	{
		var fonts = new List<(string, string)>();
		foreach (string name in OS.GetSystemFonts().Distinct()
			.OrderBy(name => name, StringComparer.OrdinalIgnoreCase))
		{
			string path = OS.GetSystemFontPath(name);
			if (Fonts.Extensions.Contains(path.GetExtension().ToLowerInvariant()))
				fonts.Add((name, path));
		}

		return fonts.ToArray();
	}

	// One font's button, which takes on that font when first hovered.
	private partial class FontRow : ToggleButton
	{
		// Keeps the name clear of the checkmark and the dot.
		private const int NameInset = 26;
		// The name is a child, not the button's text, so its font can't resize the button.
		private readonly Label _name = new()
		{
			HorizontalAlignment = HorizontalAlignment.Center,
			VerticalAlignment = VerticalAlignment.Center,
			// A long name is cut off, so it never widens the window.
			ClipText = true,
			GrowVertical = GrowDirection.Both,
		};
		private bool _previewed;

		public string Path { get; }
		public string FontName => _name.Text;

		// Godot needs a constructor without parameters.
		public FontRow() { }

		public FontRow(string name, string path, Action press)
			: base(new MenuEntry(""), _ => press())
		{
			Path = path;
			_name.Text = name;
			Button.CustomMinimumSize = new Vector2(0, RowHeight);
			Button.ClipContents = true;
			// The icon then fits the button instead of the button fitting the icon.
			Button.ExpandIcon = true;
			Button.AddThemeConstantOverride("icon_max_width", CheckWidth);
			Button.AddChild(_name);
			_name.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
			_name.OffsetLeft = NameInset;
			_name.OffsetRight = -NameInset;
			Button.MouseEntered += Preview;
		}

		// The name is not the button's text, so it takes on the pulse here.
		public override void _Process(double delta)
		{
			base._Process(delta);

			if (IsOn)
				_name.AddThemeColorOverride("font_color", Button.GetThemeColor("font_pressed_color"));
			else
				_name.RemoveThemeColorOverride("font_color");
		}

		private void Preview()
		{
			if (_previewed)
				return;

			_previewed = true;
			Font font = Fonts.Load(Path);
			if (font is null)
				return;

			_name.AddThemeFontOverride("font", font);
			// Some fonts look like the default one, so mark that it is loaded.
			Button.Icon = Icons.Load("check");
		}
	}
}
