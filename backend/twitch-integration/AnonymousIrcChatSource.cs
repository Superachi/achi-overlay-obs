using Godot;
using System;

// Reads Twitch chat over IRC without logging in to an account.
public partial class AnonymousIrcChatSource : Node, IChatSource
{
	private static readonly Logger _log = Log.For("Twitch");

	private const string Url = "wss://irc-ws.chat.twitch.tv:443";
	// Twitch accepts "justinfan" followed by digits as an anonymous user.
	private const string Nickname = "justinfan12345";
	// A quiet connection was seen closing after 60 s, so ping more often than that.
	private const double HeartbeatSeconds = 30;

	private readonly WebSocketPeer _socket = new();
	private string _channel = "";
	private bool _loggedIn;
	private bool _stayConnected; // False once Leave is called.
	private readonly BackoffTimer _reconnectTimer = new();

	// Raised once for every chat message received.
	public event Action<ChatMessage> MessageReceived;

	public override void _Ready()
	{
		_socket.HeartbeatInterval = HeartbeatSeconds;
		_reconnectTimer.Timeout += Connect;
		AddChild(_reconnectTimer);
	}

	public override void _Process(double delta)
	{
		// A WebSocketPeer only sends and receives when polled.
		_socket.Poll();
		WebSocketPeer.State state = _socket.GetReadyState();

		if (state == WebSocketPeer.State.Open && !_loggedIn)
			LogIn();

		while (_socket.GetAvailablePacketCount() > 0)
			ReadPacket();

		if (state == WebSocketPeer.State.Closed)
		{
			_log.Info("Twitch connection closed (code {Code}).", _socket.GetCloseCode());
			// Nothing left to poll until the next Connect.
			SetProcess(false);

			if (_stayConnected)
				ScheduleReconnect();
		}
	}

	private void Connect()
	{
		_loggedIn = false;

		Error error = _socket.ConnectToUrl(Url);
		if (error != Error.Ok)
		{
			_log.Error("Could not connect to Twitch: {Error}", error);
			SetProcess(false);
			ScheduleReconnect();
			return;
		}

		SetProcess(true);
	}

	private void ScheduleReconnect()
	{
		double delay = _reconnectTimer.Schedule();
		_log.Info("Reconnecting to Twitch in {Delay} s.", delay);
	}

	private void LogIn()
	{
		_socket.SendText("CAP REQ :twitch.tv/tags twitch.tv/commands");
		_socket.SendText($"NICK {Nickname}");
		_loggedIn = true;

		SendJoin();
	}

	private void SendJoin()
	{
		if (_channel == "")
			_log.Warning("No Twitch channel set in user://config.cfg.");
		else
			_socket.SendText($"JOIN #{_channel}");
	}

	// One packet can hold several IRC lines.
	private void ReadPacket()
	{
		string packet = _socket.GetPacket().GetStringFromUtf8();

		foreach (string line in packet.Split("\r\n", StringSplitOptions.RemoveEmptyEntries))
			HandleLine(line);
	}

	private void HandleLine(string line)
	{
		// Twitch disconnects clients that don't answer with the same payload.
		//   Twitch:  PING :tmi.twitch.tv
		//   Us:      PONG :tmi.twitch.tv
		if (line.StartsWith("PING"))
			_socket.SendText("PONG" + line.Substring("PING".Length));

		// "001" is Twitch's welcome: the connection works, so start over with a short delay.
		if (line.StartsWith(":tmi.twitch.tv 001 "))
			_reconnectTimer.Reset();

		ChatMessage message = IrcMessageParser.Parse(line);
		if (message != null)
			MessageReceived?.Invoke(message);
		else
			// Raw IRC lines hold chat text, so only at Debug.
			_log.Debug("IRC: {Line}", line);
	}

	// Can be called again to switch to another channel.
	public void JoinChannel(string channel)
	{
		string previous = _channel;
		// IRC channel names are lowercase and get their "#" when joining.
		_channel = channel.Trim().TrimStart('#').ToLowerInvariant();
		_stayConnected = true;
		_reconnectTimer.Cancel();

		WebSocketPeer.State state = _socket.GetReadyState();

		// A connection that is opening or closing picks up the new name when it logs in.
		if (state == WebSocketPeer.State.Closed)
			Connect();
		else if (state == WebSocketPeer.State.Open && _loggedIn)
		{
			if (previous != "")
				_socket.SendText($"PART #{previous}");

			SendJoin();
		}
	}

	public void Leave()
	{
		_stayConnected = false;
		_reconnectTimer.Cancel();
		_socket.Close();
	}
}
