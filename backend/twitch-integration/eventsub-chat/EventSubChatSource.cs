using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Godot;

// Reads a channel's chat through EventSub instead of IRC, while the user is logged in
// (issue #31). It asks for "channel.chat.message" on the connection EventSubSource keeps.
// Whoever uses it joins again when a new connection starts: see SwitchingChatSource.
public partial class EventSubChatSource : Node, IChatSource
{
	private static readonly Logger _log = Log.For("Twitch");

	private const string ChatType = "channel.chat.message";

	private readonly TwitchAuth _auth;
	private readonly EventSubSource _events;
	// The channel to read, lower case; "" for none.
	private string _channel = "";
	// Moves on at every join, so a lookup for a channel left behind is dropped.
	private int _join;
	// The subscription of each channel, to end it when the channel is left. They belong
	// to one connection, and are forgotten with it.
	private readonly Dictionary<string, string> _subscriptions = [];

	// Godot needs a constructor without parameters.
	public EventSubChatSource() { }

	public EventSubChatSource(TwitchAuth auth, EventSubSource events)
	{
		_auth = auth;
		_events = events;
	}

	public event Action<ChatMessage> MessageReceived;

	// Raised with the channel when EventSub can't give its chat, so the caller can read it
	// another way. Retryable: it may work on a new connection (a failed call, a token that
	// ran out). Otherwise Twitch said no: no such channel, refused, or banned there.
	public event Action<string, bool> Unavailable;

	// Raised with the channel (also through Unavailable) when no such account exists.
	public event Action<string> ChannelNotFound;

	// Raised with the channel when Twitch has accepted the subscription: chat is coming in.
	public event Action<string> Listening;

	public override void _Ready()
	{
		_events.NotificationReceived += OnNotification;
		_events.SessionLost += _subscriptions.Clear;
		_events.SubscriptionRevoked += OnRevoked;
	}

	public override void _ExitTree()
	{
		_events.NotificationReceived -= OnNotification;
		_events.SessionLost -= _subscriptions.Clear;
		_events.SubscriptionRevoked -= OnRevoked;
	}

	private void OnRevoked(string type)
	{
		if (type != ChatType || _channel == "")
			return;

		// Gone at Twitch: nothing to end later (and a revoked login couldn't).
		_subscriptions.Remove(_channel);
		Unavailable?.Invoke(_channel, false);
	}

	public void JoinChannel(string channel)
	{
		_channel = channel;
		_join++;
		EndOldSubscriptions();
		Subscribe();
	}

	public void Leave()
	{
		_channel = "";
		_join++;
		EndOldSubscriptions();
	}

	// Ends the subscriptions of every channel but the current one.
	private async void EndOldSubscriptions()
	{
		foreach (string channel in _subscriptions.Keys.Where(c => c != _channel).ToList())
		{
			string id = _subscriptions[channel];
			_subscriptions.Remove(channel);
			try
			{
				if (!await EventSubSubscriber.Delete(this, id, _auth.AccessToken))
					_log.Warning("Could not end the Twitch chat subscription of {Channel}.", channel);
			}
			catch (Exception e)
			{
				_log.Error("Ending a Twitch chat subscription failed: {Reason}", e.Message);
			}
		}
	}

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

			// No answer: the token may be the problem, so check it, and try again later.
			if (broadcasterId is null)
			{
				_log.Warning("Twitch chat: could not look up the channel {Channel}.", channel);
				_auth.RecheckToken();
				Unavailable?.Invoke(channel, true);
				return;
			}

			if (broadcasterId == "")
			{
				_log.Warning("Twitch chat: could not find the channel {Channel}.", channel);
				ChannelNotFound?.Invoke(channel);
				Unavailable?.Invoke(channel, false);
				return;
			}

			var (result, reason, id) = await EventSubSubscriber.Subscribe(this, ChatType, "1",
				new Dictionary<string, string>
				{
					["broadcaster_user_id"] = broadcasterId,
					["user_id"] = _auth.UserId,
				}, sessionId, _auth.AccessToken);

			// On the connection it was made on, or it is gone with it.
			if (sessionId != _events.SessionId)
				return;

			if (id != "")
				_subscriptions[channel] = id;

			// Left in the meantime: the subscription just made is for a channel left behind.
			if (join != _join)
			{
				EndOldSubscriptions();
				return;
			}

			Report(channel, result, reason);
		}
		catch (Exception e)
		{
			_log.Error("Reading Twitch chat through EventSub failed: {Reason}", e.Message);
			Unavailable?.Invoke(channel, true);
		}
	}

	private void Report(string channel, SubscribeResult result, string reason)
	{
		switch (result)
		{
			case SubscribeResult.Created:
			case SubscribeResult.AlreadyThere:
				_log.Info("Listening for chat of {Channel} through EventSub.", channel);
				Listening?.Invoke(channel);
				break;
			case SubscribeResult.TokenRejected:
				// Renew the token, and start over on a new connection.
				_log.Warning("Twitch rejected the login: {Reason}", reason);
				_auth.RecheckToken();
				Unavailable?.Invoke(channel, true);
				_events.Reconnect();
				break;
			case SubscribeResult.Refused:
				_log.Warning("Twitch chat of {Channel} not available: {Reason}", channel, reason);
				Unavailable?.Invoke(channel, false);
				break;
			default:
				_log.Warning("Could not get Twitch chat of {Channel}: {Reason}", channel, reason);
				Unavailable?.Invoke(channel, true);
				break;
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

			MessageReceived?.Invoke(EventSubChatParser.Parse(notification.EventJson));
		}
		catch (JsonException)
		{
			_log.Warning("Could not read a Twitch chat message.");
		}
	}
}
