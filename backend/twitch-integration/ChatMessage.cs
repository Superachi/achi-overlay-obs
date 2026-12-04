// One chat message, independent of where it came from.
// Color is "#RRGGBB", or empty if the user never picked one.
public record ChatMessage(string Username, string Text, string Color, ChatRole Role);

// The sender's role in the channel. A higher value wins when someone has several.
public enum ChatRole { None, Subscriber, Vip, Moderator, Broadcaster }
