using System;
using System.Collections.Generic;
using System.Text.Json;
using Godot;

// Reads a channel's chat through EventSub instead of IRC, while the user is logged in
// (issue #31). It asks for "channel.chat.message" on the connection EventSubSource keeps.
public partial class EventSubChatSource : Node, IChatSource
{
	private const string ChatType = "channel.chat.message";

	private readonly TwitchAuth _auth;
	private readonly EventSubSource _events;
	// The channel to read, lower case; "" for none.
	private string _channel = "";
	// Moves on at every join, so a lookup for a channel left behind is dropped.
	private int _join;

	// Godot needs a constructor without parameters.
	public EventSubChatSource() { }

	public EventSubChatSource(TwitchAuth auth, EventSubSource events)
	{
		_auth = auth;
		_events = events;
	}

	public event Action<ChatMessage> MessageReceived;

	public override void _Ready()
	{
		_events.NotificationReceived += OnNotification;
		_events.SessionStarted += OnSessionStarted;
	}

	public override void _ExitTree()
	{
		_events.NotificationReceived -= OnNotification;
		_events.SessionStarted -= OnSessionStarted;
	}

	public void JoinChannel(string channel)
	{
		_channel = channel;
		_join++;
		Subscribe();
	}

	// The subscription stays at Twitch until the connection ends; messages of a channel
	// left behind are ignored in OnNotification.
	public void Leave()
	{
		_channel = "";
		_join++;
	}

	private void OnSessionStarted(string sessionId) => Subscribe();

	private async void Subscribe()
	{
		string channel = _channel;
		int join = _join;
		string sessionId = _events.SessionId;
		if (channel == "" || sessionId == "" || _auth.State != AuthState.Connected)
			return;

		try
		{
			string broadcasterId = channel == _auth.Login
				? _auth.UserId
				: await TwitchUsers.IdOf(this, channel, _auth.AccessToken);
			if (join != _join)
				return;

			if (broadcasterId == "")
			{
				Log.Warning($"Twitch chat: could not find the channel {channel}.");
				return;
			}

			var (result, reason) = await EventSubSubscriber.Subscribe(this, ChatType, "1",
				new Dictionary<string, string>
				{
					["broadcaster_user_id"] = broadcasterId,
					["user_id"] = _auth.UserId,
				}, sessionId, _auth.AccessToken);

			if (join != _join)
				return;

			switch (result)
			{
				case SubscribeResult.Created:
				case SubscribeResult.AlreadyThere:
					Log.Info($"Listening for chat of {channel} through EventSub.");
					break;
				case SubscribeResult.TokenRejected:
					Log.Warning($"Twitch rejected the login: {reason}");
					_auth.RecheckToken();
					break;
				default:
					Log.Warning($"Twitch chat of {channel} not available: {reason}");
					break;
			}
		}
		catch (Exception e)
		{
			Log.Error($"Reading Twitch chat through EventSub failed: {e.Message}");
		}
	}

	private void OnNotification(EventSubNotification notification)
	{
		if (notification.Type != ChatType)
			return;

		try
		{
			// Of an earlier channel, if the subscription is still there.
			if (EventSubChatParser.ChannelOf(notification.EventJson) != _channel)
				return;

			ChatMessage message = EventSubChatParser.Parse(notification.EventJson);
			Log.Info($"Chat (EventSub) {message.Username} [{message.Role}]: {message.Text}"
				+ $" ({message.Emotes.Count} emotes)");
			MessageReceived?.Invoke(message);
		}
		catch (JsonException)
		{
			Log.Warning("Could not read a Twitch chat message.");
		}
	}
}
