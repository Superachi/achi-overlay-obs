using System;

public enum NotificationLevel { Info, Warning, Error }

// A button on a notification, such as Reconnect. It runs on the main thread.
public record NotificationAction(string Label, Action Run);

// One message for the user. Count is how many identical ones this stands for.
public record Notification(NotificationLevel Level, string Title, string Message,
	NotificationAction Action, DateTime Time, int Count = 1)
{
	// Identical ones are shown, and listed, once. Count and time may differ.
	public bool Matches(Notification other) =>
		Level == other.Level && Title == other.Title && Message == other.Message;
}
