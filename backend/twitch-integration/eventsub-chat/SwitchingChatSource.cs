using System;
using System.Linq;
using Godot;

// The chat source the widgets use (issue #31). Reads chat through EventSub while the user
// is logged in and the connection is up, and through anonymous IRC otherwise, or when
// EventSub can't give a channel. Only one of the two reads at a time, so a message never
// shows twice.
public partial class SwitchingChatSource : Node, IChatSource
{
	private static readonly Logger _log = Log.For("Twitch");

	private const string ChatScope = "user:read:chat";

	private readonly IChatSource _irc;
	private readonly EventSubChatSource _eventSub;
	private readonly EventSubSource _events;
	private readonly TwitchAuth _auth;
	private string _channel = "";
	// The source reading now, or null before a channel was joined and after Leave.
	private IChatSource _active;
	// Set when EventSub gave up on the current channel; cleared by joining another one,
	// by logging out, and, if the failure may pass, by a new connection.
	private bool _fellBack;
	private bool _mayPass;

	// Godot needs a constructor without parameters.
	public SwitchingChatSource() { }

	public SwitchingChatSource(IChatSource irc, EventSubChatSource eventSub, EventSubSource events,
		TwitchAuth auth)
	{
		_irc = irc;
		_eventSub = eventSub;
		_events = events;
		_auth = auth;
	}

	public event Action<ChatMessage> MessageReceived;

	public override void _Ready()
	{
		// The sources are nodes, and run from the tree.
		AddChild((Node)_irc);
		AddChild(_eventSub);

		_irc.MessageReceived += message => MessageReceived?.Invoke(message);
		_eventSub.MessageReceived += message => MessageReceived?.Invoke(message);
		_eventSub.Unavailable += OnUnavailable;
		_eventSub.ChannelNotFound += OnChannelNotFound;
		_eventSub.Listening += OnListening;
		_events.SessionStarted += OnSessionStarted;
		_events.SessionLost += Update;
		_auth.StateChanged += Update;
	}

	public override void _ExitTree()
	{
		_events.SessionStarted -= OnSessionStarted;
		_events.SessionLost -= Update;
		_auth.StateChanged -= Update;
	}

	public void JoinChannel(string channel)
	{
		_channel = channel;
		_fellBack = false;
		_mayPass = false;
		// Also when the source stays the same, as it has to change channel.
		Switch(Choose(), true);
	}

	public void Leave()
	{
		_channel = "";
		Switch(null, true);
	}

	// EventSub needs the login, the permission and a connection that is up.
	private IChatSource Choose()
	{
		bool usable = _auth.State == AuthState.Connected && _auth.Scopes.Contains(ChatScope)
			&& _events.SessionId != "";
		return usable && !_fellBack ? _eventSub : _irc;
	}

	private void OnSessionStarted(string sessionId)
	{
		// A new connection is a new chance.
		if (_mayPass)
		{
			_fellBack = false;
			_mayPass = false;
		}

		Update();
	}

	// The login or the connection came or went.
	private void Update()
	{
		if (_auth.State != AuthState.Connected)
		{
			_fellBack = false;
			_mayPass = false;
		}

		if (_active is not null)
			Switch(Choose(), false);
	}

	private void OnChannelNotFound(string channel) => Info(channel, $"could not find the channel {channel}");

	private void OnListening(string channel) => Info(channel, $"connected to {channel}");

	// Tells the user in the chat itself, as a message from "info". Only about the channel
	// being read: an answer for one left behind is dropped.
	private void Info(string channel, string text)
	{
		if (channel == _channel)
			MessageReceived?.Invoke(new ChatMessage("info", text, "", ChatRole.None, []));
	}

	private void OnUnavailable(string channel, bool mayPass)
	{
		if (channel != _channel || _fellBack)
			return;

		_fellBack = true;
		_mayPass = mayPass;
		_log.Info("EventSub can't give the chat of {Channel}.", channel);
		Switch(Choose(), false);
	}

	private void Switch(IChatSource next, bool rejoin)
	{
		if (next == _active && !rejoin)
			return;

		IChatSource previous = _active;
		if (next != previous)
			previous?.Leave();

		_active = next;
		if (next is null)
			return;

		// Only when the source changes, not at every channel change.
		if (next != previous)
			_log.Info("Reading chat through {Source}.", next == _eventSub ? "EventSub" : "IRC");

		next.JoinChannel(_channel);
	}
}
