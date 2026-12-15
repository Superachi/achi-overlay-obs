using System;
using Godot;

// The top bar's bell: opens or closes the list of notifications, and shows how many
// are unread.
public partial class BellButton : ActionButton
{
	private int _shown = -1;

	// Godot needs a constructor without parameters.
	public BellButton() { }

	private BellButton(Action toggle) : base(new MenuEntry("", toggle,
		Tooltip: "Notifications", Icon: Icons.Load("bell")))
	{
	}

	// The panels go in the control the other floating panels are in.
	public static BellButton Create(Control panels, Func<Rect2> freeArea)
	{
		NotificationsPanel panel = null;

		return new BellButton(() =>
		{
			if (GodotObject.IsInstanceValid(panel) && !panel.IsClosing)
			{
				panel.Close();
				return;
			}

			panel = new NotificationsPanel(freeArea);
			panels.AddChild(panel);
		});
	}

	public override void _Process(double delta)
	{
		base._Process(delta);

		int unread = Notifications.Unread;
		if (unread == _shown)
			return;

		_shown = unread;
		Text = unread switch { 0 => "", > 99 => "99+", _ => unread.ToString() };
	}
}
