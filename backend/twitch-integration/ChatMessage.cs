using System.Collections.Generic;

// One chat message, independent of where it came from.
// Color is "#RRGGBB", or empty if the user never picked one.
// Emotes are the parts of Text that are shown as pictures, in order and not overlapping.
// UserId is the sender's Twitch number, or "" when not known, such as for a notice.
public record ChatMessage(string Username, string Text, string Color, ChatRole Role,
	IReadOnlyList<EmoteRange> Emotes, string UserId = "");

// The sender's role in the channel. A higher value wins when someone has several.
public enum ChatRole { None, Subscriber, Vip, Moderator, Broadcaster }
