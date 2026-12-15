using System;
using System.Collections.Generic;
using Godot;

// Our own menu: a panel with a row per entry, which fades and grows in.
// An entry with children opens another PopupList next to it, at any depth.
public partial class PopupList : PanelContainer
{
	// The MenuEntry style of a title line.
	public const string HeadingStyle = "PopupListHeading";

	private readonly Transition _transition;
	private readonly VBoxContainer _rows = new();
	// Submenus are made the first time their row is hovered.
	private readonly Dictionary<Button, PopupList> _submenus = [];
	private PopupList _openSubmenu;

	// Godot needs a constructor without parameters.
	public PopupList() { }

	public PopupList(MenuEntry[] entries)
	{
		// Looks defined in theme.tres.
		ThemeTypeVariation = "PopupListPanel";
		_transition = Transition.Attach(this, TransitionStyle.Pop);

		_rows.AddThemeConstantOverride("separation", 0);
		AddChild(_rows);

		// With an icon on any line, the others get an empty one, so the texts line up.
		Texture2D blank = Array.Exists(entries, entry => entry.Icon is not null)
			? ImageTexture.CreateFromImage(Image.CreateEmpty(16, 16, false, Image.Format.Rgba8))
			: null;

		foreach (MenuEntry entry in entries)
		{
			if (entry.IsSeparator)
				_rows.AddChild(CreateSeparator());
			else
				_rows.AddChild(CreateRow(entry, blank));
		}
	}

	// Raised when a row here or in a submenu was chosen.
	public event Action Chosen;

	public bool IsOpen => _transition.IsShowing;

	// Set when the list itself was built upwards, so its submenus are too: below
	// there may be what it opened from, such as the bar at the bottom.
	public bool Upwards { get; set; }

	public override void _Notification(int what)
	{
		// Submenus are next to us, not inside, so they don't go with us by themselves.
		if (what != NotificationPredelete)
			return;

		foreach (PopupList submenu in _submenus.Values)
		{
			if (IsInstanceValid(submenu))
				submenu.QueueFree();
		}
	}

	public void Open()
	{
		// Take the smallest size that fits the rows.
		ResetSize();
		_transition.Show();
	}

	public void Close()
	{
		_transition.Hide();
		CloseSubmenu();
	}

	// Whether a point on screen is on this list or an open submenu.
	public bool ContainsPoint(Vector2 point)
	{
		return IsOpen && (GetGlobalRect().HasPoint(point) || _openSubmenu?.ContainsPoint(point) == true);
	}

	// A line with some room above and below it, in pixels.
	private const int SeparatorGap = 5;

	private static MarginContainer CreateSeparator()
	{
		var margin = new MarginContainer { MouseFilter = MouseFilterEnum.Ignore };
		margin.AddThemeConstantOverride("margin_top", SeparatorGap);
		// One less below: the line sits a pixel above the middle of its own height.
		margin.AddThemeConstantOverride("margin_bottom", SeparatorGap - 1);
		margin.AddChild(new HSeparator { MouseFilter = MouseFilterEnum.Ignore });
		return margin;
	}

	private Button CreateRow(MenuEntry entry, Texture2D blank)
	{
		bool hasSubmenu = entry.Children is not null;
		var row = new Button
		{
			ThemeTypeVariation = entry.Style ?? "PopupListRow",
			Text = hasSubmenu ? $"{entry.Label}   ›" : entry.Label,
			Icon = entry.Icon ?? blank,
			Alignment = HorizontalAlignment.Left,
		};

		if (entry.Style == HeadingStyle)
		{
			// A title line: it can't be chosen, so a click on it does nothing.
			row.Disabled = true;
			row.MouseEntered += CloseSubmenu;
		}
		else if (hasSubmenu)
		{
			row.MouseEntered += () => OpenSubmenu(row, entry.Children);
		}
		else
		{
			row.MouseEntered += CloseSubmenu;
			row.Pressed += () => Choose(entry.OnPressed);
			// Not on submenu rows: it would cover the submenu.
			Tooltip.Attach(row, entry.Tooltip);
		}

		return row;
	}

	private void Choose(Action action)
	{
		// A row that is still fading out does nothing.
		if (!IsOpen)
			return;

		action?.Invoke();
		CloseAfterChoice();
	}

	private void CloseAfterChoice()
	{
		Close();
		Chosen?.Invoke();
	}

	private void OpenSubmenu(Button row, MenuEntry[] entries)
	{
		if (!IsOpen)
			return;

		if (!_submenus.TryGetValue(row, out PopupList submenu))
		{
			submenu = new PopupList(entries);
			submenu.Chosen += CloseAfterChoice;
			// Next to us, not inside: a container would undo its position and scale.
			GetParent().AddChild(submenu);
			_submenus[row] = submenu;
		}

		if (_openSubmenu == submenu)
			return;

		CloseSubmenu();
		Place(submenu, row);
		submenu.Open();
		_openSubmenu = submenu;
	}

	private void CloseSubmenu()
	{
		_openSubmenu?.Close();
		_openSubmenu = null;
	}

	// Right of its row, or left where the screen ends. Its top is level with the row,
	// or when building upwards, its bottom.
	private void Place(PopupList submenu, Button row)
	{
		Vector2 size = submenu.GetCombinedMinimumSize();
		Vector2 origin = GetParent<Control>().GlobalPosition;
		Vector2 screen = GetViewportRect().Size;

		bool fitsRight = origin.X + Position.X + Size.X + size.X <= screen.X;
		float x = fitsRight ? Position.X + Size.X : Position.X - size.X;
		float top = Position.Y + row.Position.Y;
		submenu.Upwards = Upwards || origin.Y + top + size.Y > screen.Y;
		// The space our panel leaves around its rows, so that edges line up.
		float padding = Size.Y - _rows.Size.Y;
		float y = submenu.Upwards ? top + row.Size.Y + padding - size.Y : top;
		// Too long for either way: as far as the screen allows.
		y = Mathf.Max(Mathf.Min(y, screen.Y - origin.Y - size.Y), -origin.Y);

		submenu.Position = new Vector2(x, y);
		// Grow out of the corner that touches us.
		submenu.PivotOffset = new Vector2(fitsRight ? 0 : size.X, submenu.Upwards ? size.Y : 0);
	}
}
