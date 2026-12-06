using System;
using System.Text.Json;
using Godot;

// Logs each follow, sub, cheer and raid the channel gets. Nothing reacts to them yet (issue #31).
public partial class StreamEventLogger : Node
{
	private static readonly Logger _log = Log.For("Twitch");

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
				_log.Warning("Twitch event of an unknown type: {Type}", notification.Type);
			else
			{
				_log.Info("{Event}", streamEvent.DescribeWithoutMessage());
				_log.Debug("{Event}", streamEvent.Describe());
			}
		}
		catch (JsonException)
		{
			_log.Warning("Could not read the Twitch event {Type}.", notification.Type);
		}
	}
}
