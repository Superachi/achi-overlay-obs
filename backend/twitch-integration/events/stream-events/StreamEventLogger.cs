using System;
using System.Text.Json;
using Godot;

// Logs each follow, sub, cheer and raid the channel gets. Nothing reacts to them yet (issue #31).
public partial class StreamEventLogger : Node
{
	private readonly EventSubSource _source;

	// Godot needs a constructor without parameters.
	public StreamEventLogger() { }

	public StreamEventLogger(EventSubSource source)
	{
		_source = source;
	}

	public override void _Ready()
	{
		_source.NotificationReceived += OnNotification;
	}

	public override void _ExitTree()
	{
		_source.NotificationReceived -= OnNotification;
	}

	private static void OnNotification(EventSubNotification notification)
	{
		// Chat is for the chat source.
		if (notification.Type.StartsWith("channel.chat."))
			return;

		try
		{
			StreamEvent streamEvent = StreamEventParser.Parse(notification.Type, notification.EventJson);
			if (streamEvent is null)
				Log.Warning($"Twitch event of an unknown type: {notification.Type}");
			else
				Log.Info(streamEvent.Describe());
		}
		catch (JsonException)
		{
			Log.Warning($"Could not read the Twitch event {notification.Type}.");
		}
	}
}
