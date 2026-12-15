// The theme type variation of a notification's box, which has the colour of its level.
public static class NoticeStyle
{
	public static string For(NotificationLevel level) => level switch
	{
		NotificationLevel.Warning => "NoticeWarning",
		NotificationLevel.Error => "NoticeError",
		_ => "NoticeInfo",
	};

	// "Title" or "Title ×3".
	public static string Heading(Notification notification)
	{
		return notification.Count > 1 ? $"{notification.Title}  ×{notification.Count}" : notification.Title;
	}
}
