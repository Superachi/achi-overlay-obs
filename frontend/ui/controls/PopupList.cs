using System;
using System.Collections.Generic;
using Godot;

// Our own menu: a panel with a row per entry, which fades and grows in.
// An entry with children opens another PopupList next to it, at any depth.
public partial class PopupList : PanelContainer
{
	private const float StartScale = 0.8f;
	private const float AnimationSpeed = 20;

	// 0 is closed, 1 is fully open.
	private readonly SmoothValue _open = new(AnimationSpeed);
	// Submenus are made the first time their row is hovered.
	private readonly Dictionary<Button, PopupList> _submenus = [];
	private PopupList _openSubmenu;

	// Godot needs a constructor without parameters.
	public PopupList() { }

	public PopupList(MenuEntry[] entries)
	{
		// Looks defined in theme.tres.
		ThemeTypeVariation = "PopupListPanel";
		Visible = false;

		var rows = new VBoxContainer();
		rows.AddThemeConstantOverride("separation", 0);
		AddChild(rows);

		foreach (MenuEntry entry in entries)
			rows.AddChild(CreateRow(entry));
	}

	// Raised when a row here or in a submenu was chosen.
	public event Action Chosen;

	public bool IsOpen => _open.Target > 0;

	public override void _Process(double delta)
	{
		float open = _open.Update(delta);

		Visible = open > 0;
		Modulate = new Color(1, 1, 1, open);
		Scale = Vector2.One * Mathf.Lerp(StartScale, 1, open);
	}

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
		_open.Target = 1;
		MouseBehaviorRecursive = MouseBehaviorRecursiveEnum.Inherited;
	}

	public void Close()
	{
		_open.Target = 0;
		// Still visible while it fades, but clicks go to what is behind it.
		MouseBehaviorRecursive = MouseBehaviorRecursiveEnum.Disabled;
		CloseSubmenu();
	}

	// Whether a point on screen is on this list or an open submenu.
	public bool ContainsPoint(Vector2 point)
	{
		return IsOpen && (GetGlobalRect().HasPoint(point) || _openSubmenu?.ContainsPoint(point) == true);
	}

	private Button CreateRow(MenuEntry entry)
	{
		bool hasSubmenu = entry.Children is not null;
		var row = new Button
		{
			ThemeTypeVariation = "PopupListRow",
			Text = hasSubmenu ? $"{entry.Label}   ›" : entry.Label,
			Icon = entry.Icon,
			Alignment = HorizontalAlignment.Left,
		};

		if (hasSubmenu)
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

	// Right of its row, or left and higher up where the screen ends.
	private void Place(PopupList submenu, Button row)
	{
		Vector2 size = submenu.GetCombinedMinimumSize();
		Vector2 origin = GetParent<Control>().GlobalPosition;
		Vector2 screen = GetViewportRect().Size;

		bool fitsRight = origin.X + Position.X + Size.X + size.X <= screen.X;
		float x = fitsRight ? Position.X + Size.X : Position.X - size.X;
		float y = Mathf.Min(Position.Y + row.Position.Y, screen.Y - origin.Y - size.Y);

		submenu.Position = new Vector2(x, y);
		// Grow out of the side that touches us.
		submenu.PivotOffset = new Vector2(fitsRight ? 0 : size.X, 0);
	}
}
