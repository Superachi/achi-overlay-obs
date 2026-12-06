using System;
using Godot;

// Listens for the events of the logged-in user's channel over Twitch's EventSub WebSocket
// (issue #31). It connects while TwitchAuth is connected, subscribes to the events in
// EventSubTopics, keeps the connection alive and moves it when Twitch asks.
public partial class EventSubSource : Node
{
	private static readonly Logger _log = Log.For("Twitch");

	private const string Url = "wss://eventsub.wss.twitch.tv/ws?keepalive_timeout_seconds=30";
	// Added to Twitch's keepalive time before a quiet connection counts as lost.
	private const double KeepaliveSlackSeconds = 2;

	private readonly TwitchAuth _auth;
	private readonly BackoffTimer _retry = new();
	private WebSocketPeer _socket;
	// The connection Twitch asked us to move to, until it has said welcome.
	private WebSocketPeer _next;
	private string _sessionId = "";
	private double _keepaliveSeconds;
	private ulong _lastMessageMs;
	// Whether we should be connected: false while logged out.
	private bool _wanted;

	// Godot needs a constructor without parameters.
	public EventSubSource() { }

	public EventSubSource(TwitchAuth auth)
	{
		_auth = auth;
	}

	// Raised for every event Twitch sends.
	public event Action<EventSubNotification> NotificationReceived;

	// Raised with the type when Twitch ends a subscription, a banned chat for one.
	public event Action<string> SubscriptionRevoked;

	// The connection to ask for events on, or "" while there is none.
	public string SessionId => _sessionId;

	// Raised when a new connection is ready for subscriptions (not when one is moved: the
	// subscriptions come along then).
	public event Action<string> SessionStarted;

	public override void _Ready()
	{
		_retry.Timeout += Connect;
		AddChild(_retry);
		SetProcess(false);

		_auth.StateChanged += OnAuthChanged;
		// The login may already be there.
		OnAuthChanged();
	}

	public override void _ExitTree()
	{
		_auth.StateChanged -= OnAuthChanged;
		_socket?.Close();
		_next?.Close();
	}

	public override void _Process(double delta)
	{
		if (_socket is not null)
			Pump(_socket);

		if (_next is not null)
			Pump(_next);

		PollClosing();
		CheckKeepalive();
	}

	private void OnAuthChanged()
	{
		bool connected = _auth.State == AuthState.Connected;
		if (connected && !_wanted)
			Start();
		else if (!connected && _wanted)
			Stop();
	}

	private void Start()
	{
		_wanted = true;
		_retry.Reset();
		Connect();
	}

	private void Stop()
	{
		_wanted = false;
		_retry.Cancel();
		CloseSocket(_socket);
		CloseSocket(_next);
		_socket = null;
		_next = null;
		ClearSession();
		SetProcess(_closing.Count > 0);
		_log.Info("Stopped listening for Twitch events.");
	}

	private void Connect()
	{
		if (!_wanted)
			return;

		CloseSocket(_socket);
		ClearSession();
		_socket = new WebSocketPeer();
		Error error = _socket.ConnectToUrl(Url);
		if (error != Error.Ok)
		{
			_log.Error("Could not connect to Twitch events: {Error}", error);
			_socket = null;
			ScheduleRetry();
			return;
		}

		SetProcess(true);
	}

	private void ScheduleRetry()
	{
		if (!_wanted)
			return;

		double delay = _retry.Schedule();
		_log.Info("Reconnecting to Twitch events in {Delay} s.", delay);
	}

	// A WebSocketPeer only sends and receives when polled.
	private void Pump(WebSocketPeer socket)
	{
		socket.Poll();
		while (socket.GetAvailablePacketCount() > 0)
			HandleMessage(socket, EventSubMessage.Parse(socket.GetPacket().GetStringFromUtf8()));

		if (socket.GetReadyState() == WebSocketPeer.State.Closed)
			OnClosed(socket);
	}

	private void OnClosed(WebSocketPeer socket)
	{
		if (socket == _next)
		{
			// The old connection carries on until Twitch ends it.
			_log.Warning("The new Twitch events connection closed before it was ready.");
			_next = null;
		}
		else if (socket == _socket)
		{
			_log.Info("Twitch events connection closed (code {Code}).", socket.GetCloseCode());
			_socket = null;
			ClearSession();
			ScheduleRetry();
		}

		if (_socket is null && _next is null)
			SetProcess(_closing.Count > 0);
	}

	// Twitch says to treat a connection as lost when it has sent nothing for longer than
	// its keepalive time. There is no replay: events in the gap are lost.
	private void CheckKeepalive()
	{
		if (_socket is null || _sessionId == "" || _keepaliveSeconds <= 0)
			return;

		double quiet = (Time.GetTicksMsec() - _lastMessageMs) / 1000.0;
		if (quiet <= _keepaliveSeconds + KeepaliveSlackSeconds)
			return;

		_log.Warning("Twitch went quiet. Reconnecting; events in between are lost.");
		DropConnection();
	}

	private void DropConnection()
	{
		CloseSocket(_socket);
		// A move that was under way is over too.
		CloseSocket(_next);
		_socket = null;
		_next = null;
		ClearSession();
		ScheduleRetry();
	}
}
