using System;
using System.Collections.Generic;
using Godot;

// The bell's list: every notification that faded unseen, newest first, with a way to
// remove one or all, and the switch for pop-ups. A floating panel, like Background and
// Logging. Opening it, and keeping it open, counts everything as read.
public partial class NotificationsPanel : FloatingPanel
{
	private static readonly Vector2 SmallestSize = new(380, 160);

	private readonly VBoxContainer _list = new() { SizeFlagsHorizontal = SizeFlags.ExpandFill };
	private readonly ActionButton _clearAll;
	private int _shownVersion = -1;
	// What the list showed last time, or null before the first.
	private HashSet<Notification> _known;

	// Godot needs a constructor without parameters.
	public NotificationsPanel() { }

	public NotificationsPanel(Func<Rect2> freeArea) : base("Notifications", () => true, freeArea)
	{
		ThemeTypeVariation = "FrostedPanel";
		CustomMinimumSize = SmallestSize;
		Rows.AddChild(new HSeparator());

		var popups = new HBoxContainer();
		popups.AddChild(new Label { Text = "Show pop-ups", SizeFlagsHorizontal = SizeFlags.ExpandFill });
		popups.AddChild(new ToggleField(() => Notifications.ShowPopups, SetShowPopups, reset: true));
		Rows.AddChild(popups);
		Rows.AddChild(new HSeparator());

		_clearAll = new ActionButton(new MenuEntry("Clear all", Notifications.Clear,
			Tooltip: "Remove every notification from the list"));
		var buttons = new HBoxContainer { Alignment = BoxContainer.AlignmentMode.End };
		buttons.AddChild(_clearAll);
		Rows.AddChild(buttons);

		var scroll = new ScrollContainer
		{
			CustomMinimumSize = new Vector2(0, 260),
			HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
		};
		scroll.AddChild(_list);
		Rows.AddChild(scroll);
	}

	public override void _Ready()
	{
		base._Ready();
		Frost.Apply(this);
	}

	public override void _Process(double delta)
	{
		base._Process(delta);

		if (!IsClosing)
			Notifications.MarkRead();

		if (_shownVersion != Notifications.Version)
			Refresh();
	}

	// Top right of the free area, below the top bar, under the bell.
	protected override void Place()
	{
		Rect2 free = FreeArea();
		Position = new Vector2(free.End.X - SmallestSize.X - Padding, free.Position.Y + Padding);
	}

	private static void SetShowPopups(bool on)
	{
		if (Notifications.ShowPopups == on)
			return;

		Notifications.SetShowPopups(on);
		ConfigLoader.SaveShowPopups(on);
	}

	private void Refresh()
	{
		_shownVersion = Notifications.Version;
		foreach (Node child in _list.GetChildren())
		{
			_list.RemoveChild(child);
			child.QueueFree();
		}

		Notification[] collected = Notifications.Collected();
		_clearAll.Disabled = collected.Length == 0;

		if (collected.Length == 0)
			_list.AddChild(new Label { Text = "No notifications.", Modulate = new Color(1, 1, 1, 0.6f) });

		// What is new since last time pops in. Not what was there when the panel opened.
		bool opening = _known is null;
		foreach (Notification notification in collected)
		{
			PopInSlot slot = null;
			slot = new PopInSlot(CreateRow(notification,
				() => slot.PopOut(() => Notifications.Remove(notification))));
			if (!opening && !_known.Contains(notification))
				slot.PopIn(0);

			_list.AddChild(slot);
		}

		_known = [.. collected];
	}

	// onRemove runs when its ✕ is clicked.
	private static Control CreateRow(Notification notification, Action onRemove)
	{
		var box = new PanelContainer { ThemeTypeVariation = NoticeStyle.Box };
		var row = new HBoxContainer();
		row.AddThemeConstantOverride("separation", Padding);

		var text = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
		text.AddChild(NoticeStyle.Header(notification.Level,
			new Label { Text = NoticeStyle.Heading(notification), ThemeTypeVariation = "WindowTitle" }));
		text.AddChild(new Label
		{
			Text = notification.Message,
			AutowrapMode = TextServer.AutowrapMode.WordSmart,
			Modulate = new Color(1, 1, 1, 0.8f),
		});
		text.AddChild(new Label
		{
			Text = $"{notification.Time:HH:mm:ss}  ·  {notification.Level}",
			ThemeTypeVariation = "GroupTitle",
		});
		row.AddChild(text);
		row.AddChild(new ActionButton(new MenuEntry("", onRemove,
			Tooltip: "Remove", Icon: Icons.Load("xmark")))
		{ SizeFlagsVertical = SizeFlags.ShrinkBegin });

		var margin = new MarginContainer();
		foreach (string side in new[] { "left", "top", "right", "bottom" })
			margin.AddThemeConstantOverride($"margin_{side}", Padding);

		margin.AddChild(row);
		box.AddChild(margin);
		return box;
	}
}
