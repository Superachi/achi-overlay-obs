using System;
using Godot;

public partial class SystemFontPicker
{
	// One font's button, which takes on that font when first hovered.
	private partial class FontRow : ToggleButton
	{
		// Every row keeps these, whatever its font and with or without the checkmark.
		private const float RowHeight = 36;
		private const int CheckWidth = 14;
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
		// Whether the name has the accent colour.
		private bool _tinted;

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
			// Only once, as every row doing this every frame is a lot of work.
			else if (_tinted)
				_name.RemoveThemeColorOverride("font_color");

			_tinted = IsOn;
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
