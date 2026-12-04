using System;
using Godot;

// Our own menu: a panel with a row per entry, which fades and grows in.
public partial class PopupList : PanelContainer
{
	private const float StartScale = 0.8f;
	private const float AnimationSpeed = 20;

	// 0 is closed, 1 is fully open.
	private readonly SmoothValue _open = new(AnimationSpeed);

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

	public bool IsOpen => _open.Target > 0;

	public override void _Process(double delta)
	{
		float open = _open.Update(delta);

		Visible = open > 0;
		Modulate = new Color(1, 1, 1, open);
		// The pivot stays top left, so it grows out of its button.
		Scale = Vector2.One * Mathf.Lerp(StartScale, 1, open);
	}

	public void Open()
	{
		// Take the smallest size that fits the rows.
		ResetSize();
		_open.Target = 1;
	}

	public void Close()
	{
		_open.Target = 0;
	}

	private Button CreateRow(MenuEntry entry)
	{
		var row = new Button
		{
			ThemeTypeVariation = "PopupListRow",
			Text = entry.Label,
			Icon = entry.Icon,
			TooltipText = entry.Tooltip ?? "",
			Alignment = HorizontalAlignment.Left,
			// Submenus come in the next iteration.
			Disabled = entry.Children is not null,
		};
		row.Pressed += () => Choose(entry.OnPressed);
		return row;
	}

	private void Choose(Action action)
	{
		// A row that is still fading out does nothing.
		if (!IsOpen)
			return;

		Close();
		action?.Invoke();
	}
}
