using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

// A modal listing the installed fonts, with a box to search them. A name is shown in
// its own font, with a checkmark, once hovered. Choosing one only gives its file's path to the caller.
public static partial class SystemFontPicker
{
	private const float ListHeight = 360;
	// Every row keeps these, whatever its font and with or without the checkmark.
	private const float RowHeight = 36;
	private const int CheckWidth = 14;
	// Found the first time the list is opened: name and file of each usable font.
	private static (string Name, string Path)[] _fonts;

	public static void Open(Node host, Action<string> choose)
	{
		_fonts ??= Find();

		var search = new LineEdit { PlaceholderText = "Search", ClearButtonEnabled = true };
		var rows = new VBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
		var scroll = new SmoothScroll
		{
			CustomMinimumSize = new Vector2(0, ListHeight),
			HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
		};
		scroll.AddChild(rows);

		var content = new VBoxContainer();
		content.AddChild(search);
		content.AddChild(scroll);
		var modal = new Modal("System fonts", content);

		var buttons = _fonts.Select(font => (font.Name, Button: new FontRow(font.Name, font.Path, () =>
		{
			modal.Close();
			choose(font.Path);
		}))).ToArray();

		foreach (var row in buttons)
			rows.AddChild(row.Button);

		search.TextChanged += text =>
		{
			foreach (var row in buttons)
				row.Button.Visible = row.Name.Contains(text.Trim(), StringComparison.OrdinalIgnoreCase);

			scroll.ScrollVertical = 0;
		};

		host.GetTree().Root.AddChild(modal);
		search.GrabFocus();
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
	private partial class FontRow : ActionButton
	{
		private readonly string _path;
		// The name is a child, not the button's text, so its font can't resize the button.
		private readonly Label _name = new()
		{
			HorizontalAlignment = HorizontalAlignment.Center,
			VerticalAlignment = VerticalAlignment.Center,
			// A long name is cut off, so it never widens the modal.
			ClipText = true,
			GrowVertical = GrowDirection.Both,
		};
		private bool _previewed;

		// Godot needs a constructor without parameters.
		public FontRow() { }

		public FontRow(string name, string path, Action press) : base(new MenuEntry("", press))
		{
			_path = path;
			_name.Text = name;
			Button.CustomMinimumSize = new Vector2(0, RowHeight);
			Button.ClipContents = true;
			// The icon then fits the button instead of the button fitting the icon.
			Button.ExpandIcon = true;
			Button.AddThemeConstantOverride("icon_max_width", CheckWidth);
			Button.AddChild(_name);
			_name.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
			Button.MouseEntered += Preview;
		}

		private void Preview()
		{
			if (_previewed)
				return;

			_previewed = true;
			Font font = Fonts.Load(_path);
			if (font is null)
				return;

			_name.AddThemeFontOverride("font", font);
			// Some fonts look like the default one, so mark that it is loaded.
			Button.Icon = Icons.Load("check");
		}
	}
}
