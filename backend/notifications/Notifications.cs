using System;
using System.Collections.Generic;
using System.Linq;

// Tells the user something that needs no answer: a status or a warning. It shows as a
// pop-up, and once left alone it is collected in a list behind the top bar's bell.
// Questions that need an answer are a Modal instead. See docs/Notifications.md.
//
//   Notifications.Warning("Layouts", "That name is taken.");
//
// Safe to call from any thread. This holds the list and raises events, and has no UI.
public static class Notifications
{
	private static readonly Logger _log = Log.For("Notify");

	// The newest this many are kept.
	private const int Kept = 50;
	private static readonly object Lock = new();
	// Newest first.
	private static readonly List<Notification> _list = [];
	private static int _unread;
	private static int _version;

	// Whether a notification pops up. Off, it goes straight to the list.
	public static bool ShowPopups { get; private set; } = true;

	// Raised on the thread that posted, for the pop-ups. Whoever handles it either shows
	// the notification, and Collects it once it was left alone, or does neither.
	public static event Action<Notification> Posted;

	// Collected and not yet seen in the list.
	public static int Unread
	{
		get { lock (Lock) return _unread; }
	}

	// Changes with every change to the list, so a view knows when to redraw.
	public static int Version
	{
		get { lock (Lock) return _version; }
	}

	public static void Info(string title, string message, NotificationAction action = null)
		=> Post(NotificationLevel.Info, title, message, action);

	public static void Warning(string title, string message, NotificationAction action = null)
		=> Post(NotificationLevel.Warning, title, message, action);

	public static void Error(string title, string message, NotificationAction action = null)
		=> Post(NotificationLevel.Error, title, message, action);

	public static void Post(NotificationLevel level, string title, string message,
		NotificationAction action = null)
	{
		var notification = new Notification(level, title, message, action, DateTime.Now);
		// The title only: whoever posts logs the cause.
		_log.Info("Notification: {Title} ({Level})", title, level);

		Action<Notification> popups = Posted;
		if (ShowPopups && popups is not null)
			popups(notification);
		else
			Collect(notification);
	}

	// Puts it in the list: a pop-up that faded by itself, or one made while pop-ups are off.
	public static void Collect(Notification notification)
	{
		lock (Lock)
		{
			Notification same = _list.FirstOrDefault(notification.Matches);
			if (same is not null)
			{
				_list.Remove(same);
				notification = notification with { Count = notification.Count + same.Count };
			}

			_list.Insert(0, notification);
			if (_list.Count > Kept)
				_list.RemoveRange(Kept, _list.Count - Kept);

			// An entry that grew counts once as unread, not again for each repeat.
			_unread = Math.Min(_unread + 1, _list.Count);
			_version++;
		}
	}

	// The list, newest first.
	public static Notification[] Collected()
	{
		lock (Lock) return _list.ToArray();
	}

	public static void MarkRead()
	{
		lock (Lock)
		{
			if (_unread == 0)
				return;

			_unread = 0;
			_version++;
		}
	}

	public static void Remove(Notification notification)
	{
		lock (Lock)
		{
			// By what it says, not the whole record: a repeat may have changed its count.
			if (_list.RemoveAll(notification.Matches) == 0)
				return;

			_unread = Math.Min(_unread, _list.Count);
			_version++;
		}

		_log.Info("Notification removed: {Title}", notification.Title);
	}

	public static void Clear()
	{
		int count;
		lock (Lock)
		{
			count = _list.Count;
			_list.Clear();
			_unread = 0;
			_version++;
		}

		_log.Info("Notification list cleared, {Count} removed", count);
	}

	public static void SetShowPopups(bool on)
	{
		if (ShowPopups == on)
			return;

		ShowPopups = on;
		_log.Info("Pop-ups switched {State}", on ? "on" : "off");
	}

	// For the start of the game, which logs nothing.
	public static void LoadShowPopups(bool on) => ShowPopups = on;
}
