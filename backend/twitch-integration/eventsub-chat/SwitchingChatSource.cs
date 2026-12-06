using System;
using System.Linq;
using Godot;

// The chat source the widgets use (issue #31). Reads chat through EventSub while the user
// is logged in, and through anonymous IRC otherwise or when EventSub can't give a channel.
// Only one of the two reads at a time, so a message never shows twice.
public partial class SwitchingChatSource : Node, IChatSource
{
	private const string ChatScope = "user:read:chat";

	private readonly IChatSource _irc;
	private readonly EventSubChatSource _eventSub;
	private readonly TwitchAuth _auth;
	private string _channel = "";
	// The source reading now, or null before a channel was joined and after Leave.
	private IChatSource _active;
	// Set when EventSub gave up on the current channel; cleared by joining another one.
	private bool _fellBack;

	// Godot needs a constructor without parameters.
	public SwitchingChatSource() { }

	public SwitchingChatSource(IChatSource irc, EventSubChatSource eventSub, TwitchAuth auth)
	{
		_irc = irc;
		_eventSub = eventSub;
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
		_auth.StateChanged += Update;
	}

	public override void _ExitTree()
	{
		_auth.StateChanged -= Update;
	}

	public void JoinChannel(string channel)
	{
		_channel = channel;
		_fellBack = false;
		// Also when the source stays the same, as it has to change channel.
		Switch(Choose(), true);
	}

	public void Leave()
	{
		_channel = "";
		Switch(null, true);
	}

	private IChatSource Choose()
	{
		bool loggedIn = _auth.State == AuthState.Connected && _auth.Scopes.Contains(ChatScope);
		return loggedIn && !_fellBack ? _eventSub : _irc;
	}

	// The login came or went.
	private void Update()
	{
		if (_active is not null)
			Switch(Choose(), false);
	}

	private void OnUnavailable(string channel)
	{
		if (channel != _channel || _fellBack)
			return;

		_fellBack = true;
		Log.Info($"EventSub can't give the chat of {channel}.");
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
			Log.Info(next == _eventSub ? "Reading chat through EventSub." : "Reading chat through IRC.");

		next.JoinChannel(_channel);
	}
}
