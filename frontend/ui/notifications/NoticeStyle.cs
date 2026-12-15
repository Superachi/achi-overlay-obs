using Godot;

// How a notification's level looks: a coloured icon. Shared by the pop-up and the list.
public static class NoticeStyle
{
	// Box looks are defined in theme.tres.
	public const string Box = "ModalPanel";

	public static Color ColorOf(NotificationLevel level) => level switch
	{
		NotificationLevel.Warning => Palette.Warning,
		NotificationLevel.Error => Palette.Problem,
		_ => Palette.Info,
	};

	// The level's icon in its colour.
	public static TextureRect Icon(NotificationLevel level)
	{
		string name = level switch
		{
			NotificationLevel.Warning => "triangle-exclamation",
			NotificationLevel.Error => "circle-xmark",
			_ => "circle-info",
		};

		return new TextureRect
		{
			Texture = Icons.Load(name),
			StretchMode = TextureRect.StretchModeEnum.KeepCentered,
			SizeFlagsVertical = Control.SizeFlags.ShrinkBegin,
			Modulate = ColorOf(level),
		};
	}

	// "Title" or "Title ×3".
	public static string Heading(Notification notification)
	{
		return notification.Count > 1 ? $"{notification.Title}  ×{notification.Count}" : notification.Title;
	}
}
