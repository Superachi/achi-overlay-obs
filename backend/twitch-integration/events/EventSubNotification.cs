// An event Twitch sent: its type, such as "channel.follow", and the event as JSON text.
public record EventSubNotification(string Type, string EventJson);
