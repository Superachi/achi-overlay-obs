// The box around each message: its looks, and how it comes and goes.
public static class ChatCardTab
{
	public static ConfigGroup[] Create(ChatWidget widget, WidgetActions actions)
	{
		return [
			new ConfigGroup("Box", [
				RectangleWindow.Create(widget, actions, widget.Style.Card, "Card box",
					"Colour or texture, corners and mask of the box around each message, in a window of its own.",
					ChatStyle.NewCard()),
				SyncAnimation(widget, actions),
				KeepNamesReadable(widget, actions),
				NameContrast(widget, actions),
				.. PaddingRows.Create(widget, actions, widget.Style.CardPadding),
			]),
			new ConfigGroup("Time to live", [
				TimeToLive(widget, actions),
			]),
			new ConfigGroup("Enter and leave", [
				ChatMotionWindow.Create(widget, actions, widget.Style),
				.. ChatSoundRows.Enter(widget, actions, widget.Sound),
			]),
		];
	}

	private static bool Moves(TextureStyle texture) => texture.Enabled && texture.Sheet.Animated;

	// Only while the card's texture or mask moves.
	private static ToggleProperty SyncAnimation(ChatWidget widget, WidgetActions actions)
	{
		RectangleStyle card = widget.Style.Card;
		return ChatRows.Toggle(widget, actions, "Sync animation",
			"On: every message shows the same frame of the animated image. Off: each message " +
			"starts at the first frame when it arrives.",
			ChatStyle.PropertyName.SyncAnimation, true) with
		{
			Shown = () => (card.Textured && Moves(card.Picture)) || Moves(card.Mask),
		};
	}

	// Not with one colour for all names, which is used as it is.
	private static ToggleProperty KeepNamesReadable(ChatWidget widget, WidgetActions actions)
	{
		return ChatRows.Toggle(widget, actions, "Keep names readable",
			"Lightens or darkens each user's name colour to stand out from the card. Switch off " +
			"to keep their exact colour, for example with outlined names.",
			ChatStyle.PropertyName.KeepNamesReadable, true) with
		{
			Shown = () => !widget.Style.OneNameColor,
		};
	}

	// Only for a texture: a coloured card's own colour says it already.
	private static ColorProperty NameContrast(ChatWidget widget, WidgetActions actions)
	{
		return ChatRows.Colour(widget, actions,
			"A colour like the card's image, so names stay readable on it: dark for a dark image, " +
			"light for a light one. It is not drawn itself.",
			ChatStyle.PropertyName.NameContrast, ChatStyle.DefaultNameContrast) with
		{
			Label = "Name contrast colour",
			Shown = () => widget.Style.Card.Textured && widget.Style.KeepNamesReadable
				&& !widget.Style.OneNameColor,
		};
	}

	// No slider: previewing a short time would remove messages for good.
	private static NumberProperty TimeToLive(ChatWidget widget, WidgetActions actions)
	{
		ChatStyle style = widget.Style;
		return new NumberProperty("Seconds (0 is forever)", 0, ChatStyle.MaxTimeToLive, 1,
			() => style.TimeToLive,
			(value, scrolled) => actions.SetSetting(widget, style, ChatStyle.PropertyName.TimeToLive,
				(float)value, scrolled),
			Reset: 0)
		{
			Tooltip = "How long a message stays before it disappears.",
		};
	}
}
