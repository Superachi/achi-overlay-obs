using System;
using Godot;

// One pop-up: a card with the level's colour, a title, the message, maybe a button and a
// close button. It fades out by itself, which collects it in the list, unless it was
// closed by hand: then the user has seen it. The timer waits while the mouse is on it,
// and while a modal is open.
public partial class Toast : PanelContainer
{
	private static readonly Logger _log = Log.For("Notify");

	private const string Group = "toasts";
	public const float Width = 340;
	private const int Padding = 10;
	private const float GlideSpeed = 14;
	// A new pop-up starts this far below its place.
	private const float RiseFrom = 24;
	// Info and warnings.
	private const double ShortSeconds = 5;
	private const double ErrorSeconds = 10;

	private readonly Label _heading = new() { ThemeTypeVariation = "WindowTitle" };
	private readonly Transition _fading;
	private double _left;
	private double _total = ShortSeconds;
	// How far it is down the screen, gliding to where the stack wants it.
	private readonly SmoothValue _y = new(GlideSpeed);
	private bool _placed;
	private bool _closing;
	// Set when closing starts: whether the list gets it once it is gone.
	private bool _collectOnExit;

	// What it says, with the count of identical ones.
	public Notification Notification { get; private set; }

	// Godot needs a constructor without parameters.
	public Toast() { }

	public Toast(Notification notification)
	{
		Notification = notification;
		AddToGroup(Group);
		ThemeTypeVariation = NoticeStyle.Box;
		CustomMinimumSize = new Vector2(Width, 0);
		// Clicks stop here: nothing behind it is selected or dropped on.
		MouseFilter = MouseFilterEnum.Stop;
		_fading = Transition.Attach(this, TransitionStyle.FadeOnly);
		_fading.Hidden += Gone;
		Restart();

		var row = new HBoxContainer();
		row.AddThemeConstantOverride("separation", Padding);

		var text = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
		text.AddChild(NoticeStyle.Header(notification.Level, _heading));
		text.AddChild(new Label
		{
			Text = notification.Message,
			AutowrapMode = TextServer.AutowrapMode.WordSmart,
			Modulate = new Color(1, 1, 1, 0.8f),
		});

		// Buttons go underneath the text.
		if (notification.Action is NotificationAction action)
		{
			var buttons = new HBoxContainer();
			buttons.AddChild(new ActionButton(new MenuEntry(action.Label, () => Run(action))));
			text.AddChild(buttons);
		}

		row.AddChild(text);

		row.AddChild(new ActionButton(new MenuEntry("", () => Close(collect: false),
			Tooltip: "Close", Icon: Icons.Load("xmark")))
		{ SizeFlagsVertical = SizeFlags.ShrinkBegin });

		var margin = new MarginContainer();
		foreach (string side in new[] { "left", "top", "right", "bottom" })
			margin.AddThemeConstantOverride($"margin_{side}", Padding);

		margin.AddChild(row);

		// The bar sits along the bottom, inside the box.
		var timer = new ToastTimerBar(() => (float)(_left / _total), NoticeStyle.ColorOf(notification.Level));
		var timerMargin = new MarginContainer();
		timerMargin.AddThemeConstantOverride("margin_left", Padding);
		timerMargin.AddThemeConstantOverride("margin_right", Padding);
		timerMargin.AddThemeConstantOverride("margin_bottom", Padding - 4);
		timerMargin.AddChild(timer);

		var rows = new VBoxContainer();
		rows.AddThemeConstantOverride("separation", 0);
		rows.AddChild(margin);
		rows.AddChild(timerMargin);
		AddChild(rows);
		ShowHeading();
	}

	// Whether any pop-up is at that point of the screen.
	public static bool Covers(SceneTree tree, Vector2 point)
	{
		foreach (Node node in tree.GetNodesInGroup(Group))
		{
			if (node is Toast { Visible: true } toast && toast.GetGlobalRect().HasPoint(point))
				return true;
		}

		return false;
	}

	public bool IsClosing => _closing;

	// Moves towards where it belongs. A new one rises into place from just below.
	public void GlideTo(Vector2 target, double delta)
	{
		if (!_placed)
		{
			_placed = true;
			_y.Jump(target.Y + RiseFrom);
		}

		_y.Target = target.Y;
		Position = new Vector2(target.X, _y.Update(delta));
	}

	public override void _Ready()
	{
		_fading.Show();
	}

	public override void _Process(double delta)
	{
		if (_closing || Modal.IsOpen || IsHovered())
			return;

		_left -= delta;
		if (_left <= 0)
			Close(collect: true);
	}

	// The same message again: the count goes up and the timer starts over.
	public void Repeat(Notification again)
	{
		Notification = Notification with { Count = Notification.Count + again.Count, Time = again.Time };
		Restart();
		ShowHeading();
	}

	// Fades out. Collected in the list, if it was left alone.
	public void Close(bool collect, bool fade = true)
	{
		if (_closing)
			return;

		_closing = true;
		RemoveFromGroup(Group);
		_collectOnExit = collect;

		if (fade)
		{
			_fading.Hide();
			return;
		}

		Gone();
	}

	private void Gone()
	{
		if (_collectOnExit)
			Notifications.Collect(Notification);

		QueueFree();
	}

	private bool IsHovered()
	{
		return GetGlobalRect().HasPoint(GetGlobalMousePosition());
	}

	private void Restart()
	{
		_total = Notification.Level == NotificationLevel.Error ? ErrorSeconds : ShortSeconds;
		_left = _total;
	}

	private void ShowHeading() => _heading.Text = NoticeStyle.Heading(Notification);

	private void Run(NotificationAction action)
	{
		try
		{
			action.Run();
		}
		catch (Exception exception)
		{
			_log.Error("The {Action} button of notification {Title} failed: {Error}",
				action.Label, Notification.Title, exception.Message);
		}

		Close(collect: false);
	}
}
