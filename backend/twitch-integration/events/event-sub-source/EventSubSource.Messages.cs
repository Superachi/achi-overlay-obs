using System;
using System.Linq;
using Godot;

// The part of EventSubSource that deals with what Twitch sends.
public partial class EventSubSource
{
	private void HandleMessage(WebSocketPeer from, EventSubMessage message)
	{
		if (from == _socket)
			_lastMessageMs = Time.GetTicksMsec();

		switch (message.Type)
		{
			case EventSubMessageType.Welcome:
				OnWelcome(from, message);
				break;
			case EventSubMessageType.Notification:
				NotificationReceived?.Invoke(
					new EventSubNotification(message.SubscriptionType, message.EventJson));
				break;
			case EventSubMessageType.Reconnect:
				OnReconnect(message);
				break;
			case EventSubMessageType.Revocation:
				_log.Warning("Twitch stopped sending {Type}: {Status}.", message.SubscriptionType, message.Status);
				SubscriptionRevoked?.Invoke(message.SubscriptionType);
				// The user took the app's access away: find out now, not at the hourly check.
				if (message.Status is "authorization_revoked" or "user_removed")
					_auth.RecheckToken();
				break;
		}
	}

	private void OnWelcome(WebSocketPeer from, EventSubMessage message)
	{
		_lastMessageMs = Time.GetTicksMsec();
		_keepaliveSeconds = message.KeepaliveSeconds;

		// The connection Twitch asked us to move to: it has the same subscriptions already,
		// and only now may the old one be closed.
		if (from == _next)
		{
			WebSocketPeer old = _socket;
			_socket = _next;
			_next = null;
			_sessionId = message.SessionId;
			CloseSocket(old);
			_log.Info("Moved to a new Twitch events connection.");
			return;
		}

		if (from != _socket)
			return;

		_sessionId = message.SessionId;
		_retry.Reset();
		SubscribeAll(message.SessionId);
		SessionStarted?.Invoke(message.SessionId);
	}

	// Twitch gives the address, to be used as it is. It closes the old connection 30 seconds
	// later, and the subscriptions come along.
	private void OnReconnect(EventSubMessage message)
	{
		if (_next is not null)
			return;

		_next = new WebSocketPeer();
		Error error = _next.ConnectToUrl(message.ReconnectUrl);
		if (error != Error.Ok)
		{
			_log.Error("Could not move to the new Twitch events connection: {Error}", error);
			_next = null;
		}
	}

	// Twitch closes a connection that has no subscription within 10 seconds of its welcome,
	// so this has to be quick.
	private async void SubscribeAll(string sessionId)
	{
		try
		{
			string token = _auth.AccessToken;
			string userId = _auth.UserId;
			string[] scopes = _auth.Scopes;
			int created = 0;
			bool refused = false;

			foreach (EventSubTopic topic in EventSubTopics.Events)
			{
				if (topic.Scope != "" && !scopes.Contains(topic.Scope))
				{
					_log.Warning("Not listening for {Type}: the Twitch login lacks {Scope}.", topic.Type, topic.Scope);
					continue;
				}

				var (result, reason, _) = await EventSubSubscriber.Subscribe(this, topic, sessionId,
					token, userId);

				// Logged out, or on another connection by now.
				if (!_wanted || sessionId != _sessionId)
					return;

				switch (result)
				{
					case SubscribeResult.Created:
					case SubscribeResult.AlreadyThere:
						created++;
						_log.Info("Listening for {Type}.", topic.Type);
						break;
					case SubscribeResult.TokenRejected:
						_log.Warning("Twitch rejected the login: {Reason}", reason);
						_auth.RecheckToken();
						DropConnection();
						return;
					case SubscribeResult.Refused:
						_log.Warning("Twitch refused {Type}: {Reason}", topic.Type, reason);
						refused = true;
						break;
					default:
						_log.Warning("Could not listen for {Type}: {Reason}", topic.Type, reason);
						break;
				}
			}

			// Asking again won't help: wait for the next login.
			if (created == 0 && refused)
			{
				_log.Warning("Twitch refused every event. Connect Twitch again to try anew.");
				Stop();
			}
		}
		catch (Exception e)
		{
			_log.Error("Listening for Twitch events failed: {Reason}", e.Message);
		}
	}
}
